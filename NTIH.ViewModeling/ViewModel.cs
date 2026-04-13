using NTIH.Modeling;

namespace NTIH.ViewModeling
{
    public abstract class ViewModel : Model
    {
        public bool IsInitialized { get => Get<bool>(); private set => Set(value); }

        public async void StartInitialize()
        {
            await Initialize();
        }

        public async Task Initialize()
        {
            await OnInitialize();
            IsInitialized = true;
        }

        protected virtual Task OnInitialize()
        {
            return Task.CompletedTask;
        }
    }
}