using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace MyApp.ViewModels
{
    /// <summary>
    /// Базовий клас для всіх ViewModel.
    /// Реалізує INotifyPropertyChanged, щоб UI знав про зміни властивостей.
    /// </summary>
    public abstract class ViewModelBase : INotifyPropertyChanged
    {
        //Подія, на яку підписується біндинг (WPF/MAUI/Avalonia).
        //Знак "?" означає, що підписників може не бути (nullable).
        public event PropertyChangedEventHandler? PropertyChanged;

        /// <summary>
        /// Повідомляє UI, що властивість змінилася.
        /// [CallerMemberName] автоматично підставляє назву властивості,
        /// з якої викликано метод, тож рядок вручну писати не потрібно.
        /// </summary>
        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

        /// <summary>
        /// Допоміжний метод: записує нове значення в поле
        /// і викликає сповіщення, лише якщо значення справді змінилося.
        /// Повертає true, якщо зміна відбулася.
        /// </summary>
        protected bool SetProperty<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
        {
            // Якщо нове значення дорівнює старому, нічого не робимо
            if (EqualityComparer<T>.Default.Equals(field, value))
                return false;

            field = value; //зберігаємо нове значення
            OnPropertyChanged(propertyName); //повідомляємо UI про зміну
            return true;
        }
    }

    /// <summary>
    /// ViewModel для особи з іменем та віком.
    /// </summary>
    public class PersonViewModel : ViewModelBase
    {
        // Приватні поля, де фактично зберігаються значення
        private string _name = string.Empty;
        private int _age;

        /// <summary>
        /// Ім'я особи. При зміні UI оновиться автоматично.
        /// </summary>
        public string Name
        {
            get => _name;
            set => SetProperty(ref _name, value);
        }

        /// <summary>
        /// Вік особи. При зміні UI оновиться автоматично.
        /// </summary>
        public int Age
        {
            get => _age;
            set => SetProperty(ref _age, value);
        }
    }
}