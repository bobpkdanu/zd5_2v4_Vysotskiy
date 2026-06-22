using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace zd5_2_Vysotskiy
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class WelcomePage : ContentPage
    {
        public WelcomePage()
        {
            InitializeComponent();
        }

        private async void OnSignInClicked(object sender, EventArgs e)
        {
            // Проверка на заполнение полей
            if (string.IsNullOrWhiteSpace(usernameEntry.Text))
            {
                await DisplayAlert("Ошибка", "Введите имя пользователя", "OK");
                return;
            }

            if (string.IsNullOrWhiteSpace(passwordEntry.Text))
            {
                await DisplayAlert("Ошибка", "Введите пароль", "OK");
                return;
            }

            // Переход на CarouselPage с передачей имени пользователя
            var carouselPage = new MainPage();
            carouselPage.SetUserData(usernameEntry.Text);

            // Используем Navigation для перехода
            await Navigation.PushAsync(carouselPage);
        }
    }
}