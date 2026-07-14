// Write a C# Sharp program to read temperature in Fahrenheit and display a suitable message according to temperature state below :

// Ask for user input so system can read temp and return a range

Console.WriteLine("Please enter temperature in Fahrenheit");
int temperature = Convert.ToInt32(Console.ReadLine());

// Set up conditional statements to display temperature message
if (temperature >=0 && temperature <= 10)
{
    Console.WriteLine("Freezing weather");
}

else if (temperature >= 11 && temperature <= 20)
{
    Console.WriteLine("Very Cold weather");
}

else if (temperature >= 21 && temperature <= 35)
{
    Console.WriteLine("Cold weather");
}

else if (temperature >= 36 && temperature <= 50)
{
    Console.WriteLine("Normal weather");
}

else if (temperature >= 51 && temperature <= 65)
{
    Console.WriteLine("It is Hot");
}

else if (temperature >= 66 && temperature <= 80)
{
    Console.WriteLine("It is Very Hot");
}