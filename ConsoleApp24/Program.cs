class Person
{
    string name;
    int age;

    public Person(string n, int a)
    {
        name = n;
        age = a;
    }
    public void g()
    {
        if (age > 0 && age < 120)
        {
            Console.WriteLine("Возраст подходит под диапозон");
        }
        else
        {
            Console.WriteLine("Возраст не может быть меньше 0 или больше 120!");
        }
    }
    public void SayHello()
    {
        Console.WriteLine($"Привет, я {name} , мне {age} лет!");
    }
}
class Program
{
    static void Main()
    {
        Person p = new Person("Маша",130);
        p.g();
        p.SayHello();
    } 
}
