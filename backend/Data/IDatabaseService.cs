using System.Data.Common;

namespace CST8414.Backend.Data;

public interface IDatabaseService
{
    DbConnection GetConnection();
}