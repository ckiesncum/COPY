
using System.ComponentModel;

namespace RDCHIME.Models
{
    public class CalendarViewModel : INotifyPropertyChanged
    {

        public event PropertyChangedEventHandler? PropertyChanged;

        private string headerMonth;
       
        public string HeaderMonth
        {
            get => headerMonth;
            set
            {
                if (headerMonth == value)
                    return;
                headerMonth = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(HeaderMonth)));
            }
        }


    }
}
