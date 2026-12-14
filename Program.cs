// See https://aka.ms/new-console-template for more information
using MyApp.ViewModels; // namespace, у якому лежить PersonViewModel

var person = new PersonViewModel();

// Підписуємося на подію зміни властивості
person.PropertyChanged += (s, e) =>
    Console.WriteLine($"Змінилась властивість: {e.PropertyName}");

person.Name = "Іван"; //виведе: Змінилась властивість: Name
person.Age = 30; //виведе: Змінилась властивість: Age
person.Age = 30; //нічого не виведе, значення те саме