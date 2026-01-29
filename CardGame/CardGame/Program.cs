using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test_Unit
{
    public class Program
    {
        static void Main(string[] args)
        {
            BoardSystem board = new BoardSystem(8, 5);
            Unit u1 = new Unit("1", 2, 30);
            Unit u2 = new Unit("2", 3, 30);
            UnitSystem unitSystem1 = new UnitSystem();
            unitSystem1.AddUnit(u1);
            UnitSystem unitSystem2 = new UnitSystem();
            unitSystem2.AddUnit(u2);
            board.SetUnitOn(u1, new Position(0, 0));
            board.SetUnitOn(u2, new Position(2, 2));
            EffectSystem effectSystem = new EffectSystem();
            //effectSystem.Excute(new DamageEffect(u1, list, u1.GetCurAtk())); Console.WriteLine("u1攻击u2");
            var player = u1;
            var CurUnits = unitSystem1;
            var enemy = unitSystem2;


            while (true)
            {
                for (int i = 0; i < 8; i++)
                {
                    for (int j = 0; j < 5; j++)
                    {
                        if (board.IsOccupied(new Position(i, j)))
                        {
                            Console.Write(board.GetUnitAt(new Position(i, j)).Name + " ");
                            //Console.Write("1 ");
                        }
                        else
                        {
                            Console.Write("0 ");
                        }
                    }
                    Console.WriteLine();
                }

                Console.WriteLine("u1 攻击力：" + u1.GetCurAtk() + "生命值：" + u1.GetCurHealth());
                Console.WriteLine("u2 攻击力：" + u2.GetCurAtk() + "生命值：" + u2.GetCurHealth());
                Console.WriteLine($"{player.Name}输入代码操作： 1.攻击 2.防御 3.移动 4.增加攻击力");
                string input = Console.ReadLine();

                switch (input)
                {
                    case "1":
                        {
                            effectSystem.Excute(new DamageEffect(player, enemy.GetUnits(), player.GetCurAtk()));
                            Console.WriteLine($"{player.Name}攻击");
                            break;
                        }
                    case "2":
                        {
                            effectSystem.ApplyModifier(player, new Modifiers("DamageReduce", damageReduce: 3, duration: 2));
                            Console.WriteLine($"{player.Name}防御");
                            break;
                        }
                    case "3":
                        {
                            Console.WriteLine("输入移动方向： 1.上 2.左 3.下 4.右");
                            string vector = Console.ReadLine();
                            switch (vector)
                            {
                                case "1":
                                    {
                                        var from = board.GetUnitPosition(player);
                                        if (from.X - 1 < 0)
                                        {
                                            Console.WriteLine("移动失败");
                                            break;
                                        }
                                        var to = new Position(from.X - 1, from.Y);
                                        board.MoveUnit(player, from, to);
                                        break;
                                    }
                                case "2":
                                    {
                                        var from = board.GetUnitPosition(player);
                                        if (from.Y - 1 < 0)
                                        {
                                            Console.WriteLine("移动失败");
                                            break;
                                        }
                                        var to = new Position(from.X, from.Y - 1);
                                        board.MoveUnit(player, from, to);
                                        break;
                                    }
                                case "3":
                                    {
                                        var from = board.GetUnitPosition(player);
                                        if (from.X + 1 > board.GetBoardLength())
                                        {
                                            Console.WriteLine("移动失败");
                                            break;
                                        }
                                        var to = new Position(from.X + 1, from.Y);
                                        board.MoveUnit(player, from, to);
                                        break;
                                    }
                                case "4":
                                    {
                                        var from = board.GetUnitPosition(player);
                                        if (from.Y + 1 >= board.GetBoardWidth())
                                        {
                                            Console.WriteLine("移动失败");
                                            break;
                                        }
                                        var to = new Position(from.X, from.Y + 1);
                                        board.MoveUnit(player, from, to);
                                        break;
                                    }

                            }
                            Console.WriteLine($"{player.Name}移动");
                            break;
                        }
                    case "4":
                        {
                            effectSystem.ApplyModifier(player, new Modifiers("AttackBonus", attackBonus: 2, duration: 2));
                            Console.WriteLine($"{player.Name}获得攻击");
                            break;
                        }
                }
                effectSystem.OnTurnEnd(CurUnits.GetUnits());
                if (player == u1)
                {
                    player = u2;
                    CurUnits = unitSystem2;
                    enemy = unitSystem1;
                }
                else
                {
                    player = u1;
                    CurUnits = unitSystem1;
                    enemy = unitSystem2;
                }
            }


            //Modifiers m1 = new Modifiers("BuffAtk", attackBonus: 2);
            //Modifiers m2 = new Modifiers("DamageReduce", damageReduce: 3);
            //Console.WriteLine("u2当前生命值：" + u2.GetCurHealth());
            //Console.WriteLine("u1当前攻击力：" + u1.GetCurAtk());
            //List<Unit> list = new List<Unit>();
            //list.Add(u2);
            //list.Add(u1);
            //EffectSystem effectSystem = new EffectSystem();
            //effectSystem.Excute(new DamageEffect(u1, list, u1.GetCurAtk())); Console.WriteLine("u1攻击u2");
            //Console.WriteLine("u2当前生命值：" + u2.GetCurHealth());
            //effectSystem.Excute(new ApplyModifierEffect(u1, list, m1)); Console.WriteLine("u1加2攻");
            //Console.WriteLine("u1当前攻击力：" + u1.GetCurAtk());
            //effectSystem.Excute(new DamageEffect(u1, list, u1.GetCurAtk())); Console.WriteLine("u1攻击u2");
            //Console.WriteLine("u2当前生命值：" + u2.GetCurHealth());
            //effectSystem.Excute(new ApplyModifierEffect(u1, list, m2)); Console.WriteLine("u2获得3减伤");
            //effectSystem.Excute(new DamageEffect(u1, list, u1.GetCurAtk())); Console.WriteLine("u1攻击u2");
            //Console.WriteLine("u2当前生命值：" + u2.GetCurHealth());
            //effectSystem.OnTurnEnd(unitSystem.GetUnits()); Console.WriteLine("回和结束");
            //Console.WriteLine("u1当前攻击力：" + u1.GetCurAtk());
            //effectSystem.Excute(new DamageEffect(u1, list, u1.GetCurAtk())); Console.WriteLine("u1攻击u2");
            //Console.WriteLine("u2当前生命值：" + u2.GetCurHealth());
        }
    }
}
