using System;

class Person
{

    public string name;
    public int ID;
    public Person()
    {
        name = "預設名字";
    }

    public Person(int id, string name)
    {
        ID = id;
        this.name = name;
    }

    

    public string GetName()
    {
        return "Person name";
    }
    public virtual string Info()
    {
        return "Person info";
    }

}



class Student : Person
{
    private int Score;
    public Student(int id, string name, int score) : base(id, name)
    {
        Score = score;
    }
    public string GetName()
    {
        return "學生name";
    }


    public override string Info()
    {
        return "學生info";
    }

    

}