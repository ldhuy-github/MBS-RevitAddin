using System.Reflection;

namespace MBS
{
    /// <summary>
    /// 
    /// </summary>
    public static class ResourceAssembly
    {
        /// <summary>
        /// Get current assembly name
        /// </summary>
        public static Assembly GetAssembly()
        {
            return Assembly.GetExecutingAssembly();
        }

        public static string GetNamespace()
        {
            return typeof(ResourceAssembly).Namespace + ".";
        }
    }
}
