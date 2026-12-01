"""Thread-safe FAISS vector index for face embeddings.

Design
------
* Metric: ``METRIC_INNER_PRODUCT`` on **L2-normalized** vectors → the returned
  scores are true cosine similarities in ``[-1, 1]``.
* Structure: ``IndexIVFFlat`` (coarse-quantized) wrapped in ``IndexIDMap2`` so
  every vector carries a stable int64 id we control. IDMap2 also supports
  ``remove_ids`` for photo deletion without a full rebuild.
* Cold-start: an IVF index must be *trained* before it can be searched. Until
  we have at least ``train_threshold`` vectors we transparently fall back to a
  brute-force ``IndexFlatIP`` (exact, no training). Once the threshold is
  crossed we train IVF and migrate. Callers never see this switch.
* Mapping: ``faiss_id (int64) → (employee_id, photo_id)`` is kept in a dict and
  persisted alongside the index so search results resolve back to people.
  ``employee_id`` is the ROFIMS EmployeeInfo.EmployeeID, stored as a string.
* Concurrency: every mutating or searching operation holds a single
  ``threading.RLock``. FAISS indexes are not thread-safe for concurrent
  add/search, so all access is serialized.

Persistence
-----------
``faiss_index.bin``  — the FAISS index (via ``faiss.write_index``)
``faiss_id_map.pkl`` — ``{"id_map": {...}, "next_id": N, "is_ivf": bool}``
"""

from __future__ import annotations

import logging
import pickle
import threading
from pathlib import Path
from typing import Dict, List, Optional, Tuple

import faiss
import numpy as np

logger = logging.getLogger(__name__)

# Result row: (employee_id, photo_id, cosine_score)
SearchHit = Tuple[str, str, float]


class FaissIndex:
    """Persistent, thread-safe ANN index mapping vectors to (employee, photo).

    All public methods are internally synchronized; the instance is safe to
    share across the FastAPI worker threadpool.
    """

    def __init__(
        self,
        dim: int = 512,
        nlist: int = 100,
        nprobe: int = 16,
        train_threshold: int = 100,
        index_path: Optional[Path] = None,
        id_map_path: Optional[Path] = None,
    ) -> None:
        """Create an empty index (call :meth:`load` or :meth:`build` to fill).

        Args:
            dim: Embedding dimensionality (512 for ArcFace).
            nlist: Number of IVF coarse cells.
            nprobe: Cells probed per query (recall/speed trade-off).
            train_threshold: Min vectors before switching flat → IVF.
            index_path: Where to persist the FAISS index binary.
            id_map_path: Where to persist the id-map pickle.
        """
        self._dim = dim
        self._nlist = nlist
        self._nprobe = nprobe
        self._train_threshold = max(train_threshold, nlist)
        self._index_path = Path(index_path) if index_path else None
        self._id_map_path = Path(id_map_path) if id_map_path else None

        self._lock = threading.RLock()
        self._id_map: Dict[int, Tuple[str, str]] = {}
        self._next_id: int = 0
        self._is_ivf: bool = False
        self._index: faiss.Index = self._new_flat_index()

    # ----------------------------------------------------------- construction
    def _new_flat_index(self) -> faiss.Index:
        """Exact brute-force index used before IVF training (cold start)."""
        return faiss.IndexIDMap2(faiss.IndexFlatIP(self._dim))

    def _new_ivf_index(self) -> faiss.Index:
        """Untrained IVF index wrapped with stable-id mapping."""
        quantizer = faiss.IndexFlatIP(self._dim)
        ivf = faiss.IndexIVFFlat(
            quantizer, self._dim, self._nlist, faiss.METRIC_INNER_PRODUCT
        )
        ivf.nprobe = self._nprobe
        return faiss.IndexIDMap2(ivf)

    # ----------------------------------------------------------------- build
    def build(
        self,
        embeddings: np.ndarray,
        ids: List[Tuple[str, str]],
    ) -> None:
        """Build the index from scratch (used on startup from the DB).

        Args:
            embeddings: ``(N, dim)`` float32 array of L2-normalized vectors.
            ids: Length-N list of ``(employee_id, photo_id)`` strings, aligned
                 row-for-row with ``embeddings``.

        Raises:
            ValueError: if shapes are inconsistent.
        """
        with self._lock:
            n = len(ids)
            if n != len(embeddings):
                raise ValueError("embeddings/ids length mismatch")

            self._id_map.clear()
            self._next_id = 0

            if n == 0:
                self._is_ivf = False
                self._index = self._new_flat_index()
                logger.info("FAISS build: empty index initialized")
                return

            vecs = self._as_matrix(embeddings)
            faiss_ids = np.arange(n, dtype=np.int64)

            if n >= self._train_threshold:
                index = self._new_ivf_index()
                # IVF training operates on the underlying index.
                faiss.extract_index_ivf(index).train(vecs)
                index.add_with_ids(vecs, faiss_ids)
                self._is_ivf = True
            else:
                index = self._new_flat_index()
                index.add_with_ids(vecs, faiss_ids)
                self._is_ivf = False

            self._index = index
            self._id_map = {int(i): ids[i] for i in range(n)}
            self._next_id = n
            logger.info(
                "FAISS build: %d vectors, mode=%s",
                n, "IVF" if self._is_ivf else "flat",
            )

    # ------------------------------------------------------------------- add
    def add(self, embedding: np.ndarray, employee_id: str, photo_id: str) -> int:
        """Add a single vector incrementally and return its faiss id.

        Handles the cold-start → IVF promotion automatically: once enough
        vectors accumulate in the flat index, it retrains as IVF in place.

        Args:
            embedding: A ``(dim,)`` float32 L2-normalized vector.
            employee_id: Owning employee's id (ROFIMS EmployeeID, as a string).
            photo_id: Source photo's id.

        Returns:
            The assigned int64 faiss id.
        """
        with self._lock:
            vec = self._as_matrix(embedding)
            fid = self._next_id

            # Promote flat → IVF the moment we have enough data to train.
            if not self._is_ivf and self.size + 1 >= self._train_threshold:
                self._promote_to_ivf(extra=(vec, fid, (employee_id, photo_id)))
                return fid

            self._index.add_with_ids(vec, np.array([fid], dtype=np.int64))
            self._id_map[fid] = (employee_id, photo_id)
            self._next_id += 1
            return fid

    def _promote_to_ivf(
        self,
        extra: Tuple[np.ndarray, int, Tuple[str, str]],
    ) -> None:
        """Rebuild current contents as a trained IVF index, plus one new vec.

        Called once, when the flat index first reaches ``train_threshold``.
        Reconstructs existing vectors from the flat index (lossless for
        IndexFlat) and retrains. Must be called while holding the lock.
        """
        vec, fid, id_pair = extra
        existing_ids = sorted(self._id_map.keys())

        if existing_ids:
            existing_vecs = np.vstack(
                [self._index.reconstruct(int(i)) for i in existing_ids]
            ).astype(np.float32)
        else:  # pragma: no cover - threshold guarantees existing vectors
            existing_vecs = np.empty((0, self._dim), dtype=np.float32)

        all_vecs = np.vstack([existing_vecs, vec]).astype(np.float32)
        all_ids = np.array(existing_ids + [fid], dtype=np.int64)

        index = self._new_ivf_index()
        faiss.extract_index_ivf(index).train(all_vecs)
        index.add_with_ids(all_vecs, all_ids)

        self._index = index
        self._is_ivf = True
        self._id_map[fid] = id_pair
        self._next_id += 1
        logger.info("FAISS promoted flat → IVF at %d vectors", self.size)

    # ---------------------------------------------------------------- search
    def search(self, embedding: np.ndarray, top_k: int = 3) -> List[SearchHit]:
        """Return up to ``top_k`` nearest neighbours as cosine-scored hits.

        Args:
            embedding: A ``(dim,)`` float32 L2-normalized query vector.
            top_k: Maximum candidates to return.

        Returns:
            List of ``(employee_id, photo_id, cosine_score)`` sorted by score
            descending. Empty if the index has no vectors.
        """
        with self._lock:
            if self.size == 0:
                return []
            vec = self._as_matrix(embedding)
            k = min(top_k, self.size)
            scores, ids = self._index.search(vec, k)

            hits: List[SearchHit] = []
            for score, fid in zip(scores[0], ids[0]):
                if fid == -1:  # FAISS pads with -1 when fewer than k found
                    continue
                mapping = self._id_map.get(int(fid))
                if mapping is None:
                    continue
                employee_id, photo_id = mapping
                hits.append((employee_id, photo_id, float(score)))
            return hits

    # ---------------------------------------------------------------- remove
    def remove_photo(self, photo_id: str) -> int:
        """Remove all vectors belonging to ``photo_id``.

        Returns the number of vectors removed. Uses ``remove_ids`` so no full
        rebuild is required (supported by both flat and IVF via IDMap2).
        """
        with self._lock:
            to_remove = [
                fid for fid, (_, pid) in self._id_map.items() if pid == photo_id
            ]
            if not to_remove:
                return 0
            selector = faiss.IDSelectorArray(
                np.array(to_remove, dtype=np.int64)
            )
            removed = self._index.remove_ids(selector)
            for fid in to_remove:
                self._id_map.pop(fid, None)
            logger.info("FAISS removed %d vec(s) for photo %s", removed, photo_id)
            return int(removed)

    def remove_employee(self, employee_id: str) -> int:
        """Remove all vectors belonging to ``employee_id``. Returns count."""
        with self._lock:
            to_remove = [
                fid for fid, (eid, _) in self._id_map.items() if eid == employee_id
            ]
            if not to_remove:
                return 0
            selector = faiss.IDSelectorArray(
                np.array(to_remove, dtype=np.int64)
            )
            removed = self._index.remove_ids(selector)
            for fid in to_remove:
                self._id_map.pop(fid, None)
            return int(removed)

    # ------------------------------------------------------------- persistence
    def save(self) -> None:
        """Persist the index binary and id-map to disk (atomic-ish)."""
        with self._lock:
            if self._index_path is None or self._id_map_path is None:
                logger.warning("FAISS save skipped: no paths configured")
                return
            self._index_path.parent.mkdir(parents=True, exist_ok=True)

            tmp_index = self._index_path.with_suffix(".tmp")
            faiss.write_index(self._index, str(tmp_index))
            tmp_index.replace(self._index_path)

            tmp_map = self._id_map_path.with_suffix(".tmp")
            with open(tmp_map, "wb") as fh:
                pickle.dump(
                    {
                        "id_map": self._id_map,
                        "next_id": self._next_id,
                        "is_ivf": self._is_ivf,
                    },
                    fh,
                    protocol=pickle.HIGHEST_PROTOCOL,
                )
            tmp_map.replace(self._id_map_path)
            logger.info("FAISS persisted (%d vectors)", self.size)

    def load(self) -> bool:
        """Load index + id-map from disk if both files exist.

        Returns:
            True if loaded successfully, False if files are missing (caller
            should then :meth:`build` from the database).
        """
        with self._lock:
            if (
                self._index_path is None
                or self._id_map_path is None
                or not self._index_path.exists()
                or not self._id_map_path.exists()
            ):
                return False
            try:
                self._index = faiss.read_index(str(self._index_path))
                with open(self._id_map_path, "rb") as fh:
                    state = pickle.load(fh)
                self._id_map = {int(k): tuple(v) for k, v in state["id_map"].items()}
                self._next_id = int(state["next_id"])
                self._is_ivf = bool(state["is_ivf"])
                if self._is_ivf:
                    faiss.extract_index_ivf(self._index).nprobe = self._nprobe
                logger.info("FAISS loaded from disk (%d vectors)", self.size)
                return True
            except Exception:  # noqa: BLE001
                logger.exception("FAISS load failed; will rebuild from DB")
                self._index = self._new_flat_index()
                self._id_map, self._next_id, self._is_ivf = {}, 0, False
                return False

    # ----------------------------------------------------------------- utils
    @property
    def size(self) -> int:
        """Number of vectors currently in the index."""
        return len(self._id_map)

    @property
    def is_trained(self) -> bool:
        """True when operating as a trained IVF index."""
        return self._is_ivf

    def _as_matrix(self, arr: np.ndarray) -> np.ndarray:
        """Coerce input to a contiguous ``(n, dim)`` float32 matrix."""
        mat = np.ascontiguousarray(arr, dtype=np.float32)
        if mat.ndim == 1:
            mat = mat.reshape(1, -1)
        if mat.shape[1] != self._dim:
            raise ValueError(
                f"Expected vectors of dim {self._dim}, got {mat.shape[1]}"
            )
        return mat
