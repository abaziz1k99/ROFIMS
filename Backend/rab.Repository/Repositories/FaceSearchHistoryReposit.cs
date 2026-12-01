using System;
using Interfaces;
using rab.Models;
using Repository;

namespace Repositories
{
    public class FaceSearchHistoryReposit : RepositoryBase<FaceSearchHistory>, IFaceSearchHistory
    {
        public FaceSearchHistoryReposit(IServiceProvider provider) : base(provider) { }
    }
}
