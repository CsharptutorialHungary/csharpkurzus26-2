using CICTrophyEvaluation.Core.Common;
using CICTrophyEvaluation.Core.Models;

namespace CICTrophyEvaluation.Core.Persistence;

public interface ITrophyRepository
{
    Either<List<TrophyRecord>, Exception> LoadAll();
    Either<TrophyRecord, Exception> Add(TrophyRecord record);
}