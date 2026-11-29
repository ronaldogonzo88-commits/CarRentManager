namespace CarRentManager
{
    internal static class Program
    {
        //main entry point for the app
        [STAThread]
        static void Main()
        {
            //configure the windows form app
            ApplicationConfiguration.Initialize();
            //show login form before opening the main
            using (loginForm login = new loginForm())
            {
                //open form1 only after a successful login
                if (login.ShowDialog() == DialogResult.OK)
                {
                    Application.Run(new Form1());
                }
            }
        }
    }
}