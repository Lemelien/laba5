namespace WinFormsView
{
    public static class Starter
    {
        public static void Initialize()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
        }

        public static void StartForm(Form form)
        {
            Application.Run(form);
        }
    }
}
