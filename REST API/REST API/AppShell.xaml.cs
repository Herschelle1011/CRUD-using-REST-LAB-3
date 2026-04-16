namespace REST_API
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute(nameof(CreateView), typeof(CreateView));
            Routing.RegisterRoute(nameof(UpdateView), typeof(UpdateView));
            Routing.RegisterRoute(nameof(ArchiveView), typeof(ArchiveView));  

        }
    }
}
