namespace Animal277
{
    internal class Program
    {
        static void Main()
        {

            //List<Animal> animals = new List<Animal>
            //{
            //    new Dog("ポチ", 3),
            //    new Cat("ミケ", 2),
            //    new Bird("肉", 3),
            //    new Dog("シロ", 5),
            //  new Cat("タマ", 1)
            //};
            //foreach (var a in animals)
            //{


            //    a.Speak();


            //}
            //Cat animal = new Cat("neko",3);
            //animal.ShowKind();
            //Animal butu = animal;
            //butu.ShowKind();

            //Animal a=new Dog("poti",3);
            //((Dog)a).Run();

            //Dog d1 = a as Dog;
            //if (d1 != null)
            //{
            //    d1.Run();
            //}
            //if (a is Dog d2)
            //{
            //    d2.Run();
            //}

            //List < IPlayble> animals = new List<IPlayble>
            //{
            //        new Dog("ポチ", 3),
            //        new Cat("ミケ", 2),
            //        new Bird("肉", 3)

            //};

            //foreach(IPlayble animal in animals)
            //{

            //    animal.Play();
            //    animal.Speak();

            //}
            //    int dg = 0, ca = 0, bi = 0;

            //    List<Animal> animals = new List<Animal>();

            //    while (true)
            //    {
            //        Console.WriteLine("クラスを選択：Dog,Cat,Bird,終了");
            //        string classname = Console.ReadLine();
            //        if(classname == "終了")
            //        {
            //            break;
            //        }
            //        switch (classname)
            //        {
            //            case "Dog":
            //                Console.WriteLine("名前を入力");
            //                string Dname = Console.ReadLine();
            //                Console.WriteLine("年齢を入力");
            //                int Dage = int.Parse(Console.ReadLine());
            //                Animal dog = new Dog(Dname, Dage);
            //                animals.Add(dog);
            //                dg++;
            //                break;
            //            case "Cat":
            //                Console.WriteLine("名前を入力");
            //                string Cname = Console.ReadLine();
            //                Console.WriteLine("年齢を入力");
            //                int Cage = int.Parse(Console.ReadLine());
            //                Animal Cat = new Cat(Cname, Cage);
            //                animals.Add(Cat);
            //                ca++;
            //                break;
            //            case "Bird":
            //                Console.WriteLine("名前を入力");
            //                string Bname = Console.ReadLine();
            //                Console.WriteLine("年齢を入力");
            //                int Bage = int.Parse(Console.ReadLine());
            //                Animal Bird = new Bird(Bname, Bage);
            //                animals.Add(Bird);
            //                bi++;
            //                break;



            //        }
            //}
            //    foreach (Animal a in animals)
            //    {
            //        a.Speak();
            //        a.ShowProfile();
            //        if (a is IPlayble b)
            //        {
            //            b.Play();
            //        }
            //        Console.WriteLine("---------------------");
            //    }
            //    Console.WriteLine($"犬:{dg}匹猫:{ca}匹鳥:{bi}羽");

            Student stu = new Student();
            stu.Name = "人";
            stu.Age = 20;
            stu.ShowProfile();

        
        
        
        
        
        
        }
    }
}


//    List<Animal> animals = new List<Animal>
//{
//    new Dog("ポチ", 3),
//    new Cat("ミケ", 2),
//    new Bird("肉", 3),
//    new Dog("シロ", 5),
//    new Cat("タマ", 1)
//};

//    foreach (var a in animals)
//    {


//        a.Speak();
//        if (a is Bird b) { b.Fly(); }

//    }