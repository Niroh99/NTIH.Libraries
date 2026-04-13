using System;
using System.Collections.Generic;
using System.Text;

namespace NTIH.ViewModeling
{
    public interface IView<T> where T : ViewModel
    {
        public T ViewModel { get; }
    }
}
