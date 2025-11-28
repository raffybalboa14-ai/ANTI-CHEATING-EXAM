namespace AntiCheatExamSystem
{
    public static class AdminSession
    {
        public static string Username { get; set; }
        public static string EmployeeID { get; set; }
        public static string FullName { get; set; }

        public static void Clear()
        {
            Username = null;
            EmployeeID = null;
            FullName = null;
        }
    }
}
