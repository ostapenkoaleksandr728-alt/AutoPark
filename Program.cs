using System;
using System.Data;

Console.WriteLine("Программа запущена...");

Console.WriteLine("Введите help, что бы вывести список команд");

while (true)
{
    Console.Write("> ");
    string input = Console.ReadLine();
    string[] parts = input.Split(' ');

    int count = 0;
    string[] car_marka = new string[2];
    string[] car_model= new string[2];
    string[] car_nomer = new string[2];

    switch (parts[0])
    {
        case "help": ShowHelp(); break;
        case "add": AddCar(ref car_marka, ref car_model, ref car_nomer, count); break;
        case "cars": ShowCar(car_marka, car_model, car_nomer, count); break;
        
    }
}

void ShowHelp()
{
    Console.WriteLine("help - вывод списка команд.");
    Console.WriteLine("add - добавление автомобиля.");
    Console.WriteLine("cars - вывод списка автомобилей.");
    return;
}

void AddCar(ref string[] car_marka, ref string[] car_model, ref string[] car_nomer, int count)
{
    Console.WriteLine("Введите информацицю об автомобиле в формате: <Марка> <модель> <регистр.номер>");
    Console.Write("> ");

    string[] add_car = Console.ReadLine().Split(' ');

    car_marka[count] = add_car[0];
    car_model[count] = add_car[1];
    car_nomer[count] = add_car[2];
    count++;

    Console.WriteLine("Автомобиль добавлен!");
    return;
}

void ShowCar(string[] car_marka,string[] car_model,string[] car_nomer, int count)
{
    for (int i = 1; i <= count; i++)
    {
        Console.WriteLine($"{i}. {car_marka} {car_model} {car_nomer}");
    }

    return;
}