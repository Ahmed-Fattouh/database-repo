using resaletrust.buyer;

namespace resaletrust.buyer
{
    internal static class program
    {
        /// <summary>
        ///  the main entry point for the application.
        /// </summary>
        [stathread]
        static void main()
        {
            // to customize application configuration such as set high dpi settings or default font,
            // see https://aka.ms/applicationconfiguration.
            applicationconfiguration.initialize();
            application.run(new loginform());
        }
    }
}