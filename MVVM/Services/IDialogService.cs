using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MVVM.Services
{
    public interface IDialogService
    {
        /// <summary>Информационное сообщение</summary>
        void ShowInfo(string message, string title = "Информация");

        /// <summary>Предупреждение</summary>
        void ShowWarning(string message, string title = "Предупреждение");

        /// <summary>Сообщение об ошибке</summary>
        void ShowError(string message, string title = "Ошибка");

        /// <summary>Запрос подтверждения (Да/Нет)</summary>
        /// <returns>true - если пользователь нажал Да, false - иначе</returns>
        bool ShowConfirmation(string message, string title = "Подтверждение");
    }
}
