namespace F.Data.Common
{
    #region Constants And Enumerates
    /// <summary>
    /// 
    /// </summary>
    public enum DataProviders
    {
        Oracle,
        MSSQL
    }
    /// <summary>
    /// This enum is used to indicate whether the connection was provided by the caller, or created by DAL, so that
    /// we can set the appropriate CommandBehavior when calling ExecuteReader()
    /// </summary>
    public enum ConnectionOwnership
    {
        /// <summary>Connection is owned and managed by DAL</summary>
        Internal,
        /// <summary>Connection is owned and managed by the caller</summary>
        External
    }
    #endregion
}