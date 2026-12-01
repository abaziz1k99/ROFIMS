# Face Recognition — User Guide

A simple, non-technical guide for ROFIMS users who **enroll** employee faces,
**search** for a person from a photo, and review the **search history**.

> You only use the ROFIMS web application. You do not need to touch any server,
> database, or the face engine — ROFIMS handles all of that behind the scenes.

---

## What this feature does

- **Enroll** — register an employee's face photos so the system can recognize
  them later.
- **Search** — upload a photo and let the system tell you *who it is* by matching
  against enrolled faces.
- **History** — see a log of every face search done in ROFIMS (who searched,
  when, the result, and the photo used).

---

## 1. Enrolling an employee's face

**Where:** `Employee Signature Upload` page (the same page also enrolls faces).

### Steps
1. Open the **Employee Signature Upload** page for the employee.
2. Find the **Face Image** section.
3. Click **Choose Face Image(s)** and select **3–5 good photos** of the person.
4. Review the selected previews. Remove any you don't want.
5. Click **Enroll Face Images**.
6. The system processes each photo and shows the result:
   - ✅ **Enrolled** — the photo was accepted.
   - ❌ **Rejected** — with a reason (e.g. *"No face detected"* or *"Quality too
     low"*). Just pick a better photo and try again.
7. The **Enrolled** count shows how many faces are now registered for that person.

### Rules to know
- You can enroll up to **10 photos per employee**.
- Each photo is checked automatically; **weak photos are skipped** (the rest still
  enroll — one bad photo won't fail the whole upload).
- You can view or delete enrolled photos at any time from the same section.

---

## 2. Choosing good photos (very important)

The quality of enrollment photos directly decides how well searches work.

### ✅ Use photos that are:
- **Clear and sharp** (not blurry).
- **Well lit** — even lighting on the face, not too dark or too bright.
- **Front-facing**, with the face filling a good part of the picture.
- A **small variety**: 1–2 straight-on, plus a slight left turn and slight right
  turn, one neutral and one natural expression.

### ❌ Avoid photos that have:
- **Side / profile views** (more than a slight turn).
- **Sunglasses, masks, or hands/hair covering the face.**
- **Dark, backlit, or washed-out** lighting.
- A **tiny face** in a large background.
- **Motion blur.**

### How many?
| Photos | Result |
|--------|--------|
| 1 | Works, but less reliable. |
| **3–5** | **Recommended — best balance.** |
| 6–10 | Fine if they're genuinely varied and good quality. |

> **Quality beats quantity.** Three sharp, well-lit photos are better than ten
> blurry ones.

---

## 3. Edited / filtered photos — please avoid

The system recognizes the **real, natural face**. Edited photos can cause wrong
or weak matches.

| Photo edit | OK? |
|------------|-----|
| Cropped, resized, format changed | ✅ Fine |
| Mild brightness/contrast fix | ✅ Fine |
| Beauty filters, skin smoothing, "beauty mode" | ❌ Avoid |
| AI face-tune / reshaping | ❌ Avoid |
| Stickers, drawings, watermark over the face | ❌ Avoid |

**Best practice:** enroll **original, unedited** photos that look like how the
person will really appear when searched.

---

## 4. Searching for a person from a photo

**Where:** `Employee Face Search` page.

### Steps
1. Open the **Employee Face Search** page.
2. Click to **upload a photo** of the person you want to identify.
3. Click the **Search Face** button.
4. Wait a moment while the system scans (usually under a second).
5. Read the result:
   - **Match found** — shows the employee's **name, rank, service ID**, a
     **confidence %**, and a **View Profile** link.
   - **No match** — no enrolled person is similar enough to the photo.

### Understanding the confidence %
- A **higher %** means a stronger, more certain match.
- A match is only shown when the score is **above the system's threshold**.
- If you get a weak or wrong match, the usual cause is **poor enrollment photos**
  or a **low-quality search photo** — improve those first.

### Tips for searching
- Use a **clear, front-facing** photo, same as enrollment advice above.
- If "No match" appears for someone you believe is enrolled, check that they
  actually have enrolled faces (Enrolled count > 0) and try a better photo.

---

## 5. Viewing search history

**Where:** `Employee Face Search History` page.

This is an **audit log** of every search done in ROFIMS. For each entry you see:

| Column | Meaning |
|--------|---------|
| **Photo** | The image that was searched (click to enlarge). |
| **Date & Time** | When the search happened. |
| **Result** | **Match** or **No Match**. |
| **Matched Person** | Name / rank / service ID (with a View Profile link). |
| **Confidence** | The match strength %. Shows **–** when there was no match. |
| **Searched By** | The ROFIMS user who ran the search. |

### Things to know
- Use the **page controls** at the bottom to move between pages (show 5, 10, or
  20 rows per page).
- Click **Refresh** to load the latest searches.
- History entries (with their images) are kept for **30 days**, then removed
  automatically.
- If the **Searched By** rank/service ID is blank, that user isn't linked to an
  employee record — they can be mapped on the **Identity User Mapping** screen.

---

## 6. Quick troubleshooting

| What you see | What to do |
|--------------|-----------|
| **"No face detected"** when enrolling | Use a clearer, front-facing, well-lit photo. |
| **"Quality too low"** when enrolling | Photo is blurry/dark/small — choose a sharper, brighter one. |
| **Search says "No match"** for an enrolled person | Confirm they have enrolled faces; try a better-quality search photo. |
| **Wrong person matched** | Improve enrollment photos; avoid edited/filtered images. |
| **Search seems slow the first time** | The engine warms up on first use; later searches are fast. |
| **Service error / unreachable** | Tell your administrator — the face service may need attention. |

---

## 7. Golden rules (summary)

1. Enroll **3–5 clear, front-facing, well-lit** photos per person.
2. Use **original, unedited** photos — **no filters or beauty mode**.
3. Add a little variety (slight left/right turn, neutral + natural expression).
4. Search with a **good-quality** photo too — results are only as good as the input.
5. A **higher confidence %** means a stronger match.
6. History is kept **30 days**; use the page controls and Refresh to browse it.
