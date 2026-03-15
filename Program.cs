namespace task_4_project
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Warrior w=new Warrior("Thor",200,70);
           Mage m = new Mage("Loki", 80, 80);
            Archer a = new Archer("stardast", 50, 90);
            Besthero[]heros=new Besthero[] {w,m,a};
            for (int i = 0; i < heros.Length; i++)
            {
                heros[i].Introduce();
                heros[i].Attack();
                heros[i].Heal();
                heros[i].Heal(50);
            }
            
        }
    }
    abstract class Besthero
    {
        string name;
        double health;
        double power;
        public Besthero(string  _name,double _health,double _power)
        {
            name = _name;
            health = _health;
            power = _power;
        }
        public abstract void Attack();
        public void Introduce()
        {
            Console.WriteLine($"Hello Iam {name}");
        }
        public string Name
        {
            get
            {
                return name;
            }
            set
            {
                name = value;
            }
        }
        public double Health
        {
            get
            {
                return health;
            }
            set
            {
                if (value >= 0)
                {
                    health = value;
                }
                else
                {
                    health = 0;
                }
            }
        }
        public double Power
        {
            get
            {
                return power;
            }
            set
            {
                if (value >= 0)
                {
                    power = value;
                }
                else
                {
                    power = 0;
                }
            }
        }
     
        public void Heal()
        {
            //Health += 20;
            Console.WriteLine($"{Name} heals 20 HP. current health {Health}");
        }
        public void Heal(double amount)
        {
            if (Health <= 0)
            {
                Console.WriteLine($"{Name} Canot be healed because he is Knock out ");
            }
            else
            {
                Health += amount;
                if (Health > 150)
                {
                    Health = 100;

                }
                    
            Console.WriteLine($"{Name} heals {amount} HP. current health {Health}");

            }
                
        }
    }
     class Warrior : Besthero
    {
        public override void Attack()
        {
            if (Health <= 0)
            {
                Console.WriteLine($"{Name} Canot Attack because he is Knock out ");
            }
           else if (Power <= 0)
            {
                Console.WriteLine($"{Name} Canot Attack because he is Knock out ");
            }
            else
            {
                Console.WriteLine($"{Name} Slashes With a Sword");
            }
                
        }
        public Warrior(string _name, double _health, double _power)
            :base(_name, _health, _power) 
        {

        }

    }
     class Mage: Besthero
    {
        public override void Attack()
        {
            if (Health <= 0)
            {
                Console.WriteLine($"{Name} Canot Attack because he is Knock out ");
            }
           else if (Power <= 0)
            {
                Console.WriteLine($"{Name} Canot Attack because he is Knock out ");
            }
            else
            {
                Console.WriteLine($"{Name} Slashes With a Sword");
            }
        }
        public Mage(string _name, double _health, double _power)
         : base(_name, _health, _power)
        {

        }
    }
    internal class Archer: Besthero
    {
        public override void Attack()
        {
            if (Health <= 0)
            {
                Console.WriteLine($"{Name} Canot Attack because he is Knock out ");
            }
          else if (Power <= 0)
            {
                Console.WriteLine($"{Name} Canot Attack because he is Knock out ");
            }
            else
            {
                Console.WriteLine($"{Name} Slashes With a Sword");
            }
        }
        public Archer(string _name, double _health, double _power)
         : base(_name, _health, _power)
        {

        }
    }
}

