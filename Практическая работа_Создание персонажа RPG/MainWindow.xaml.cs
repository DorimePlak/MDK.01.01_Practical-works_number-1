using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace CharacterCreator
{
    public partial class MainWindow : Window
    {
        private int currentPoints = 10;

        public MainWindow()
        {
            InitializeComponent();
        }

        private void Class_Checked(object sender, RoutedEventArgs e)
        {
            if (!this.IsLoaded) return;

            ResetSkills();

            if (WarriorRadio.IsChecked == true)
            {
                SetSkills(true, false, false, false, false);
                ResultTextBlock.Foreground = Brushes.DarkRed;
            }

            else if (MageRadio.IsChecked == true)
            {
                SetSkills(false, true, true, false, false);
                ResultTextBlock.Foreground = Brushes.DarkBlue;
            }

            else if (RogueRadio.IsChecked == true)
            {
                SetSkills(false, false, false, true, true);
                ResultTextBlock.Foreground = Brushes.DarkGreen;
            }

            else
            {
                SetSkills(true, true, true, true, true);
                ResultTextBlock.Foreground = Brushes.Black;
            }
        }

        private void SetSkills(bool s, bool a, bool p, bool l, bool st)
        {
            SmithingCheck.IsEnabled = s;
            AlchemyCheck.IsEnabled = a;
            PotionCheck.IsEnabled = p;
            LockpickCheck.IsEnabled = l;
            StealthCheck.IsEnabled = st;
        }

        private void Skill_Click(object sender, RoutedEventArgs e)
        {
            CheckBox cb = (CheckBox)sender;
            int cost = 0;

            if (cb == SmithingCheck) cost = 3;
            else if (cb == AlchemyCheck) cost = 4;
            else if (cb == PotionCheck) cost = 4;
            else if (cb == LockpickCheck) cost = 2;
            else if (cb == StealthCheck) cost = 3;

            if (cb.IsChecked == true)
            {
                if (currentPoints - cost < 0)
                {
                    cb.IsChecked = false;
                    MessageBox.Show("Недостаточно очков для этого навыка!");
                }
                else
                {
                    currentPoints -= cost;
                }
            }
            else
            {
                currentPoints += cost;
            }

            PointsLabel.Text = $"{currentPoints}";
        }

        private void CreateButton_Click(object sender, RoutedEventArgs e)
        {
            string name = NameTextBox.Text.Trim();
            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("Пожалуйста, введите имя персонажа.");
                return;
            }

            string charClass = "";
            if (WarriorRadio.IsChecked == true) charClass = "Воин";
            else if (MageRadio.IsChecked == true) charClass = "Маг";
            else if (ArcherRadio.IsChecked == true) charClass = "Лучник";
            else charClass = "Вор";

            string skillsList = "";
            if (SmithingCheck.IsChecked == true) skillsList += "Кузнечное дело, ";
            if (AlchemyCheck.IsChecked == true) skillsList += "Алхимия, ";
            if (PotionCheck.IsChecked == true) skillsList += "Зельеварение, ";
            if (LockpickCheck.IsChecked == true) skillsList += "Взлом замков, ";
            if (StealthCheck.IsChecked == true) skillsList += "Скрытность, ";

            if (skillsList.Length > 0)
                skillsList = skillsList.TrimEnd(',', ' ');
            else
                skillsList = "Навыки не выбраны";

            ResultTextBlock.Text = $"Имя: {name.ToUpper()}\n" +
                                   $"Класс: {charClass}\n" +
                                   $"Выбранные навыки: {skillsList}\n" +
                                   $"Остаток очков: {currentPoints}";
        }

        private void ResetButton_Click(object sender, RoutedEventArgs e)
        {
            NameTextBox.Clear();
            ResetSkills();
            WarriorRadio.IsChecked = true;
            ResultTextBlock.Text = "";
        }

        private void ResetSkills()
        {
            SmithingCheck.IsChecked = false;
            AlchemyCheck.IsChecked = false;
            PotionCheck.IsChecked = false;
            LockpickCheck.IsChecked = false;
            StealthCheck.IsChecked = false;
            currentPoints = 10;
            PointsLabel.Text = "10";
        }

        private void RandomButton_Click(object sender, RoutedEventArgs e)
        {
            Random rnd = new Random();
            string[] names = { "Артур", "Мерлин", "Леголас", "Арагорн", "Торин", "Мурзик", "Лакрица"};
            NameTextBox.Text = names[rnd.Next(names.Length)];

            int classChoice = rnd.Next(4);
            if (classChoice == 0) WarriorRadio.IsChecked = true;
            else if (classChoice == 1) MageRadio.IsChecked = true;
            else if (classChoice == 2) ArcherRadio.IsChecked = true;
            else RogueRadio.IsChecked = true;
        }
    }
}
