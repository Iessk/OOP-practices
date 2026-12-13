using System;

public class Animal
{
	public void Speak()
	{
		Console.WriteLine("Animal speaks");
	}
}

class Cat : Animal
{
	// Shadowing hides Animal.Speak using  new keyword
	public new void Speak()
	{
		Console.WriteLine("Cat meows");
	}
}

class Shadowing
{
	static void Main()
	{
		Cat cat = new Cat();
		cat.Speak();
		
		Animal animal = cat; // Upcasting cat, -> animal
		animal.Speak();
		
		Animal animal2 = new Cat(); // Upcasting, cat -> animal
        animal2.Speak();
        
        ((Cat)animal2).Speak(); // Downcasting, animal -> cat
	}
}
