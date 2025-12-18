using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

using Models.Interfaces;
using Models.DTO;
using DbRepos;
using Services.Interfaces;
namespace Services;

public class FriendsServiceActive : IFriendsServiceActive
{
    //classic singleton lock pattern using an instance lock object
    private readonly object s_instanceLock = new();

    //allow datasource shift att application level, through service injected as singleton
    private FriendsDataSource _datasource;
    public FriendsDataSource ActiveDataSource
    {
        get
        {
            lock (s_instanceLock)
            {
                return _datasource;
            }
        }
        set
        {
            lock (s_instanceLock)
            {
                _datasource = value;
            }
        }
    }

    public FriendsServiceActive(IConfiguration configuration)
    {
        //At startup, read from configuration to determine the active datasource
        _datasource = configuration["DataService:DataSource"] switch
        {
            // "WebApi" => FriendsDataSource.WebApi,
            "SQLDatabase" => FriendsDataSource.SQLDatabase,
            _ => FriendsDataSource.SQLDatabase
        };
    }
}

