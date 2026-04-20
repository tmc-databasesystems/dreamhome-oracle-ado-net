using Oracle_ADO_NET.Models;

namespace Oracle_ADO_NET.Services
{
    /// <summary>
    /// Oracle Services interface
    /// </summary>
 
    public interface IOracleServices
    {
        /// <summary>
        /// Get all branches using ADO.NET
        /// </summary>
        
        Task<IEnumerable<Branch>> GetAllBranches();


        /// <summary>
        /// Get all branches using ADO.NET (disconnected later)
        /// </summary>

        Task<IEnumerable<Branch>> GetAllBranchesDisconnected();


        /// <summary>
        /// Get all branches using ADO.NET using the micro-ORM Dapper
        /// </summary>

        Task<IEnumerable<Branch>> GetAllBranchesDapper();


        /// <summary>
        /// Get all properties managed by a given staffNo using ADO.NET using a stored procedure with JSON as the return type
        /// </summary>
        /// <param name="staffNo">staffNo to filter on</param>

        Task<string> GetPropertiesByStaffNoJson(string staffNo);


        /// <summary>
        /// Get all properties managed by a given staffNo using ADO.NET using a stored procedure using SYS_REFCURSOR as the return type
        /// </summary>
        /// <param name="staffNo">staffNo to filter on</param>
        /// 

        Task<IEnumerable<PropertyForRent>> GetPropertiesByStaffNoRefCursor(string staffNo);


        /// <summary>
        /// Get count of properties managed by a given staffNo using ADO.NET using a function
        /// </summary>
        /// <param name="staffNo">staffNo to filter on</param>

        Task<int> GetPropertyCountForStaff(string staffNo);
    }
}
