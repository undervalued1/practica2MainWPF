using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WPF_praktikaa7.Classes
{
    public class Role : ObservableObject
    {
        private ObservableCollection<User> _user;
        public ObservableCollection<User> Users
        {
            get => _user;
            set => SetProperty(ref _user, value);
        }

        private int _id;
        public int Id
        {
            get => _id;
            set => SetProperty(ref _id, value);
        }

        private int _title;
        public int Title
        {
            get => _title;
            set => SetProperty(ref _title, value);
        }
    }
}
