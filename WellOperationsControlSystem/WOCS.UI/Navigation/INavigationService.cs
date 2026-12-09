using System.Windows;

namespace WOCS.UI.Navigation
{
    public interface INavigationService
    {
        void NavigateToDashboard();
        void GoBack();
        void NavigateTo<TView>(Guid jobId) where TView : FrameworkElement;
        void NavigateToPage<TView>() where TView : class;
    }
}
