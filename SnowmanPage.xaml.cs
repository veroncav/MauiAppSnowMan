using Microsoft.Maui.Layouts;

namespace MauiAppSnowMan;

public partial class SnowmanPage : ContentPage
{
    // Список действий для снеговика
    List<string> tekstid = new() { "Hide the snowman", "Show the snowman", "Change the color", "Melting snowman", "Dancing snowman" };

    // Части снеговика
    BoxView head, middle, bottom, eyeLeft, eyeRight, nose, button1, button2, button3, hatBrim, hatTop, scarf;
    List<BoxView> smileDots = new();
    Picker picker;
    Slider slider;
    Stepper stepper;
    Button actionButton;

    // Скорость анимации
    int actionSpeed = 500;

    public SnowmanPage()
    {
        // Фоновое изображение
        var bgImage = new Image
        {
            Aspect = Aspect.AspectFill,
            Source = "snow.jpg"
        };

        // Picker для выбора действия
        picker = new Picker
        {
            Title = "Select action!",
            TextColor = Colors.Black,
            ItemsSource = tekstid
        };

        // Оборачиваем Picker в рамку для красоты
        var pickerFrame = new Frame
        {
            Content = picker,
            CornerRadius = 45,
            Padding = new Thickness(10, 5),
            BackgroundColor = Colors.White,
            BorderColor = Colors.Black,
            HasShadow = false
        };

        // Кнопка запуска действия
        actionButton = new Button
        {
            Text = "Start the action",
            CornerRadius = 25,
            BackgroundColor = Color.FromArgb("#4A90E2"),
            TextColor = Colors.White
        };
        actionButton.Clicked += OnActionButtonClicked;

        // Основной AbsoluteLayout
        var layout = new AbsoluteLayout();
        AbsoluteLayout.SetLayoutBounds(bgImage, new Rect(0, 0, 1, 1));
        AbsoluteLayout.SetLayoutFlags(bgImage, AbsoluteLayoutFlags.All);
        layout.Children.Add(bgImage);

        AbsoluteLayout.SetLayoutBounds(pickerFrame, new Rect(0.5, 0.05, 250, 50));
        AbsoluteLayout.SetLayoutFlags(pickerFrame, AbsoluteLayoutFlags.PositionProportional);
        layout.Children.Add(pickerFrame);

        AbsoluteLayout.SetLayoutBounds(actionButton, new Rect(0.5, 0.13, 200, 50));
        AbsoluteLayout.SetLayoutFlags(actionButton, AbsoluteLayoutFlags.PositionProportional);
        layout.Children.Add(actionButton);

        // Нижний шар
        bottom = new BoxView { BackgroundColor = Colors.White, CornerRadius = 130 };
        AbsoluteLayout.SetLayoutBounds(bottom, new Rect(0.5, 0.75, 230, 230));
        AbsoluteLayout.SetLayoutFlags(bottom, AbsoluteLayoutFlags.PositionProportional);
        layout.Children.Add(bottom);

        // Средний шар
        middle = new BoxView { BackgroundColor = Colors.White, CornerRadius = 100 };
        AbsoluteLayout.SetLayoutBounds(middle, new Rect(0.5, 0.55, 180, 180));
        AbsoluteLayout.SetLayoutFlags(middle, AbsoluteLayoutFlags.PositionProportional);
        layout.Children.Add(middle);

        // Голова
        head = new BoxView { BackgroundColor = Colors.White, CornerRadius = 80 };
        AbsoluteLayout.SetLayoutBounds(head, new Rect(0.5, 0.38, 140, 140));
        AbsoluteLayout.SetLayoutFlags(head, AbsoluteLayoutFlags.PositionProportional);
        layout.Children.Add(head);

        // Глаза
        eyeLeft = new BoxView { BackgroundColor = Colors.Black, CornerRadius = 6 };
        AbsoluteLayout.SetLayoutBounds(eyeLeft, new Rect(0.46, 0.36, 12, 12));
        AbsoluteLayout.SetLayoutFlags(eyeLeft, AbsoluteLayoutFlags.PositionProportional);
        layout.Children.Add(eyeLeft);

        eyeRight = new BoxView { BackgroundColor = Colors.Black, CornerRadius = 6 };
        AbsoluteLayout.SetLayoutBounds(eyeRight, new Rect(0.54, 0.36, 12, 12));
        AbsoluteLayout.SetLayoutFlags(eyeRight, AbsoluteLayoutFlags.PositionProportional);
        layout.Children.Add(eyeRight);

        // Нос (морковка)
        nose = new BoxView { BackgroundColor = Colors.OrangeRed, Rotation = -5, CornerRadius = 4 };
        AbsoluteLayout.SetLayoutBounds(nose, new Rect(0.5, 0.385, 40, 6));
        AbsoluteLayout.SetLayoutFlags(nose, AbsoluteLayoutFlags.PositionProportional);
        layout.Children.Add(nose);

        // Улыбка
        var points = new (double x, double y)[]
        {
            (0.46, 0.40), (0.475, 0.408), (0.5, 0.41), (0.525, 0.408), (0.54, 0.40)
        };
        foreach (var (x, y) in points)
        {
            var dot = new BoxView { BackgroundColor = Colors.Black, CornerRadius = 3 };
            AbsoluteLayout.SetLayoutBounds(dot, new Rect(x, y, 6, 6));
            AbsoluteLayout.SetLayoutFlags(dot, AbsoluteLayoutFlags.PositionProportional);
            layout.Children.Add(dot);
            smileDots.Add(dot);
        }

        // Пуговицы
        button1 = new BoxView { BackgroundColor = Colors.Black, CornerRadius = 6 };
        AbsoluteLayout.SetLayoutBounds(button1, new Rect(0.5, 0.53, 12, 12));
        AbsoluteLayout.SetLayoutFlags(button1, AbsoluteLayoutFlags.PositionProportional);
        layout.Children.Add(button1);

        button2 = new BoxView { BackgroundColor = Colors.Black, CornerRadius = 6 };
        AbsoluteLayout.SetLayoutBounds(button2, new Rect(0.5, 0.58, 12, 12));
        AbsoluteLayout.SetLayoutFlags(button2, AbsoluteLayoutFlags.PositionProportional);
        layout.Children.Add(button2);

        button3 = new BoxView { BackgroundColor = Colors.Black, CornerRadius = 6 };
        AbsoluteLayout.SetLayoutBounds(button3, new Rect(0.5, 0.63, 12, 12));
        AbsoluteLayout.SetLayoutFlags(button3, AbsoluteLayoutFlags.PositionProportional);
        layout.Children.Add(button3);

        // Шарф
        scarf = new BoxView { BackgroundColor = Colors.DeepSkyBlue, CornerRadius = 8 };
        AbsoluteLayout.SetLayoutBounds(scarf, new Rect(0.5, 0.45, 140, 18));
        AbsoluteLayout.SetLayoutFlags(scarf, AbsoluteLayoutFlags.PositionProportional);
        layout.Children.Add(scarf);

        // Шляпа
        hatTop = new BoxView { BackgroundColor = Colors.Red, CornerRadius = 4 };
        AbsoluteLayout.SetLayoutBounds(hatTop, new Rect(0.5, 0.29, 100, 50));
        AbsoluteLayout.SetLayoutFlags(hatTop, AbsoluteLayoutFlags.PositionProportional);
        layout.Children.Add(hatTop);

        hatBrim = new BoxView { BackgroundColor = Colors.Red, CornerRadius = 4 };
        AbsoluteLayout.SetLayoutBounds(hatBrim, new Rect(0.5, 0.315, 130, 12));
        AbsoluteLayout.SetLayoutFlags(hatBrim, AbsoluteLayoutFlags.PositionProportional);
        layout.Children.Add(hatBrim);

        // Слайдер для прозрачности
        slider = new Slider { Minimum = 0, Maximum = 1, Value = 1 };
        slider.ValueChanged += OnOpacityChanged;
        AbsoluteLayout.SetLayoutBounds(slider, new Rect(0.5, 0.92, 300, 40));
        AbsoluteLayout.SetLayoutFlags(slider, AbsoluteLayoutFlags.PositionProportional);
        layout.Children.Add(slider);

        // Степпер для скорости анимации
        stepper = new Stepper { Minimum = 100, Maximum = 2000, Increment = 100, Value = 500 };
        stepper.ValueChanged += (s, e) => { actionSpeed = (int)e.NewValue; };
        AbsoluteLayout.SetLayoutBounds(stepper, new Rect(0.5, 0.97, 200, 40));
        AbsoluteLayout.SetLayoutFlags(stepper, AbsoluteLayoutFlags.PositionProportional);
        layout.Children.Add(stepper);

        // Устанавливаем содержимое страницы
        Content = layout;
    }

    // Изменяем прозрачность всех элементов снеговика
    private void OnOpacityChanged(object sender, ValueChangedEventArgs e)
    {
        var all = new View[] { head, middle, bottom, eyeLeft, eyeRight, nose, button1, button2, button3, hatBrim, hatTop, scarf };
        foreach (var v in all)
            v.Opacity = e.NewValue;
        foreach (var d in smileDots)
            d.Opacity = e.NewValue;
    }

    // Обработчик кнопки действий
    private async void OnActionButtonClicked(object sender, EventArgs e)
    {
        if (picker.SelectedItem == null) return;
        string action = picker.SelectedItem.ToString();

        var all = new View[] { head, middle, bottom, eyeLeft, eyeRight, nose, button1, button2, button3, hatBrim, hatTop, scarf };
        switch (action)
        {
            case "Hide the snowman":
                foreach (var v in all) v.IsVisible = false;
                foreach (var d in smileDots) d.IsVisible = false;
                break;

            case "Show the snowman":
                foreach (var v in all) v.IsVisible = true;
                foreach (var d in smileDots) d.IsVisible = true;
                break;

            case "Change the color":
                head.BackgroundColor = middle.BackgroundColor = bottom.BackgroundColor = Colors.Beige;
                await Task.Delay(3000);
                head.BackgroundColor = middle.BackgroundColor = bottom.BackgroundColor = Colors.White;
                break;

            case "Melting snowman":
                var fadeTasks = all.Select(v => v.FadeTo(0, (uint)actionSpeed)).ToList();
                foreach (var d in smileDots) fadeTasks.Add(d.FadeTo(0, (uint)actionSpeed));
                await Task.WhenAll(fadeTasks);
                await Task.Delay(2000);
                foreach (var v in all) { v.Opacity = 1; v.IsVisible = true; }
                foreach (var d in smileDots) { d.Opacity = 1; d.IsVisible = true; }
                break;

            case "Dancing snowman":
                var moveLeft = all.Select(v => v.TranslateTo(-30, 0, (uint)actionSpeed)).ToList();
                foreach (var d in smileDots) moveLeft.Add(d.TranslateTo(-30, 0, (uint)actionSpeed));
                await Task.WhenAll(moveLeft);

                var moveRight = all.Select(v => v.TranslateTo(30, 0, (uint)actionSpeed)).ToList();
                foreach (var d in smileDots) moveRight.Add(d.TranslateTo(30, 0, (uint)actionSpeed));
                await Task.WhenAll(moveRight);

                var moveCenter = all.Select(v => v.TranslateTo(0, 0, (uint)actionSpeed)).ToList();
                foreach (var d in smileDots) moveCenter.Add(d.TranslateTo(0, 0, (uint)actionSpeed));
                await Task.WhenAll(moveCenter);
                break;
        }
    }
}
