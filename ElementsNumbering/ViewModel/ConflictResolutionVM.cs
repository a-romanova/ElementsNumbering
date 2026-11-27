using System;
using MVVM;

namespace ElementsNumbering.ViewModel
{
    public class ConflictResolutionVM : ViewModelBase
    {
        public string Message { get; }
        public ConflictResolution Resolution { get; private set; } = ConflictResolution.Cancel;

        public RelayCommand CancelCommand { get; }
        public RelayCommand SkipCommand { get; }
        public RelayCommand WriteAllCommand { get; }

        public event Action<ConflictResolution> ResolutionSelected;

        public ConflictResolutionVM(string message)
        {
            Message = message;
            CancelCommand = new RelayCommand(_ => SelectResolution(ConflictResolution.Cancel));
            SkipCommand = new RelayCommand(_ => SelectResolution(ConflictResolution.SkipConflicts));
            WriteAllCommand = new RelayCommand(_ => SelectResolution(ConflictResolution.WriteAll));
        }

        private void SelectResolution(ConflictResolution resolution)
        {
            Resolution = resolution;
            ResolutionSelected?.Invoke(resolution);
        }
    }
}