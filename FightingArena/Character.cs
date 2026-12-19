using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FightingArena
{
    internal class Character
    {
        public string Name { get; private set; }
        public int HP { get; private set; }
        public int AttackPower { get; private set; }

        public Character(string name, int hp, int attackPower)
        {
            Name = name;
            HP = hp;
            AttackPower = attackPower;
        }

        public void Attack(Character target)
        {
            Console.WriteLine(Name + "Menyerang" + target.Name);
            target.ReceiveDamage(AttackPower);
        }

        public void ReceiveDamage(int damage)
        {
            HP -= damage;

            if (HP < 0)
            {
                HP = 0;
            }
            Console.WriteLine(Name + "Menerima" + damage + "damage");
        }

        public void Heal(int amount)
        {
            HP += amount;

            if (HP > 100)
            {
                HP = 100;
            }

            Console.WriteLine(Name + " memulihkan HP.");
        }
    }
}
