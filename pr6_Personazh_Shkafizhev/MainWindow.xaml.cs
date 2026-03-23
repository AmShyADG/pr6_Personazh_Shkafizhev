using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace CharacterCreator
{
    public partial class MainWindow : Window
    {
        private int maxSkillPoints = 10;
        private Dictionary<CheckBox, int> skillCosts = new Dictionary<CheckBox, int>();
        private bool isInitializing = true; // Флаг для предотвращения ошибок при инициализации

        public MainWindow()
        {
            InitializeComponent();
            InitializeSkillCosts();
            isInitializing = false;
            UpdatePointsLeftDisplay();
        }

        private void InitializeSkillCosts()
        {
            skillCosts[SmithingCheck] = 3;
            skillCosts[AlchemyCheck] = 4;
            skillCosts[PotionCheck] = 4;
            skillCosts[LockpickCheck] = 2;
            skillCosts[StealthCheck] = 3;
        }

        private void UpdatePointsLeftDisplay()
        {
            try
            {
                int totalCost = GetTotalSkillCost();
                int pointsLeft = maxSkillPoints - totalCost;
                PointsLeftText.Text = $"Использовано очков: {totalCost} / {maxSkillPoints} (осталось: {pointsLeft})";
                PointsLeftText.Foreground = pointsLeft >= 0 ? System.Windows.Media.Brushes.DarkGreen : System.Windows.Media.Brushes.Red;
            }
            catch (Exception ex)
            {
                // Обработка ошибок при инициализации
                System.Diagnostics.Debug.WriteLine($"Ошибка в UpdatePointsLeftDisplay: {ex.Message}");
            }
        }

        private int GetTotalSkillCost()
        {
            int total = 0;
            foreach (var kvp in skillCosts)
            {
                try
                {
                    if (kvp.Key != null && kvp.Key.IsChecked == true)
                    {
                        total += kvp.Value;
                    }
                }
                catch { }
            }
            return total;
        }

        private void SkillCheck_Changed(object sender, RoutedEventArgs e)
        {
            if (isInitializing) return;

            try
            {
                int totalCost = GetTotalSkillCost();

                if (totalCost > maxSkillPoints)
                {
                    ((CheckBox)sender).IsChecked = false;
                    MessageBox.Show($"Превышен лимит очков навыков! (макс. {maxSkillPoints})", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                }

                UpdatePointsLeftDisplay();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка в SkillCheck_Changed: {ex.Message}");
            }
        }

        private void ClassRadio_Checked(object sender, RoutedEventArgs e)
        {
            if (isInitializing) return;

            try
            {
                string selectedClass = GetSelectedClass();

                // Включаем все навыки по умолчанию
                EnableAllSkills(true);

                // Ограничиваем навыки в зависимости от класса
                switch (selectedClass)
                {
                    case "Воин":
                        // Воин может использовать кузнечное дело
                        SetSkillEnabled(SmithingCheck, true);
                        // Но не может использовать алхимию, зельеварение, взлом и скрытность
                        SetSkillEnabled(AlchemyCheck, false);
                        SetSkillEnabled(PotionCheck, false);
                        SetSkillEnabled(LockpickCheck, false);
                        SetSkillEnabled(StealthCheck, false);

                        // Снимаем галочки с недоступных навыков
                        UncheckSkill(AlchemyCheck);
                        UncheckSkill(PotionCheck);
                        UncheckSkill(LockpickCheck);
                        UncheckSkill(StealthCheck);
                        break;

                    case "Маг":
                        // Маг может использовать алхимию и зельеварение
                        SetSkillEnabled(AlchemyCheck, true);
                        SetSkillEnabled(PotionCheck, true);
                        // Не может использовать кузнечное дело, взлом и скрытность
                        SetSkillEnabled(SmithingCheck, false);
                        SetSkillEnabled(LockpickCheck, false);
                        SetSkillEnabled(StealthCheck, false);

                        UncheckSkill(SmithingCheck);
                        UncheckSkill(LockpickCheck);
                        UncheckSkill(StealthCheck);
                        break;

                    case "Лучник":
                        // Лучник может использовать скрытность и взлом
                        SetSkillEnabled(StealthCheck, true);
                        SetSkillEnabled(LockpickCheck, true);
                        // Не может использовать кузнечное дело, алхимию и зельеварение
                        SetSkillEnabled(SmithingCheck, false);
                        SetSkillEnabled(AlchemyCheck, false);
                        SetSkillEnabled(PotionCheck, false);

                        UncheckSkill(SmithingCheck);
                        UncheckSkill(AlchemyCheck);
                        UncheckSkill(PotionCheck);
                        break;

                    case "Вор":
                        // Вор может использовать взлом и скрытность
                        SetSkillEnabled(LockpickCheck, true);
                        SetSkillEnabled(StealthCheck, true);
                        // Не может использовать кузнечное дело, алхимию и зельеварение
                        SetSkillEnabled(SmithingCheck, false);
                        SetSkillEnabled(AlchemyCheck, false);
                        SetSkillEnabled(PotionCheck, false);

                        UncheckSkill(SmithingCheck);
                        UncheckSkill(AlchemyCheck);
                        UncheckSkill(PotionCheck);
                        break;
                }

                UpdatePointsLeftDisplay();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка в ClassRadio_Checked: {ex.Message}");
            }
        }

        private void SetSkillEnabled(CheckBox skill, bool enabled)
        {
            try
            {
                if (skill != null)
                {
                    skill.IsEnabled = enabled;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка при установке состояния навыка: {ex.Message}");
            }
        }

        private void UncheckSkill(CheckBox skill)
        {
            try
            {
                if (skill != null && skill.IsChecked == true)
                {
                    skill.IsChecked = false;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка при снятии галочки: {ex.Message}");
            }
        }

        private void EnableAllSkills(bool enable)
        {
            try
            {
                if (SmithingCheck != null) SmithingCheck.IsEnabled = enable;
                if (AlchemyCheck != null) AlchemyCheck.IsEnabled = enable;
                if (PotionCheck != null) PotionCheck.IsEnabled = enable;
                if (LockpickCheck != null) LockpickCheck.IsEnabled = enable;
                if (StealthCheck != null) StealthCheck.IsEnabled = enable;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка в EnableAllSkills: {ex.Message}");
            }
        }

        private void CreateButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Получаем имя
                string name = NameTextBox.Text.Trim();
                if (string.IsNullOrEmpty(name))
                {
                    MessageBox.Show("Введите имя персонажа!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Определяем класс
                string characterClass = GetSelectedClass();

                // Получаем выбранные навыки
                List<string> skills = GetSelectedSkills();

                // Проверяем лимит очков
                int totalCost = GetTotalSkillCost();
                if (totalCost > maxSkillPoints)
                {
                    MessageBox.Show($"Превышен лимит очков навыков! Максимум: {maxSkillPoints}, использовано: {totalCost}",
                        "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Формируем результат
                string result = $"=== Персонаж создан ===\n\n";
                result += $"Имя: {name}\n";
                result += $"Класс: {characterClass}\n\n";
                result += $"Использовано очков навыков: {totalCost}/{maxSkillPoints}\n\n";

                if (skills.Count > 0)
                {
                    result += "Навыки:\n";
                    foreach (string skill in skills)
                    {
                        result += $"  • {skill}\n";
                    }
                }
                else
                {
                    result += "Навыки: не выбраны\n";
                }

                ResultTextBox.Text = result;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при создании персонажа: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ResetButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Очищаем имя
                NameTextBox.Text = string.Empty;

                // Сбрасываем класс на первый
                WarriorRadio.IsChecked = true;

                // Снимаем все галочки с навыков
                UncheckSkill(SmithingCheck);
                UncheckSkill(AlchemyCheck);
                UncheckSkill(PotionCheck);
                UncheckSkill(LockpickCheck);
                UncheckSkill(StealthCheck);

                // Включаем все навыки
                EnableAllSkills(true);

                // Очищаем результат
                ResultTextBox.Text = string.Empty;

                // Обновляем отображение очков
                UpdatePointsLeftDisplay();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сбросе: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void RandomButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Random random = new Random();

                // Случайное имя
                string[] names = { "Артур", "Мерлин", "Леголас", "Арагорн", "Гэндальф", "Торин", "Боромир", "Фарамир", "Гимли", "Эовин" };
                NameTextBox.Text = names[random.Next(names.Length)];

                // Случайный класс
                RadioButton[] classRadios = { WarriorRadio, MageRadio, ArcherRadio, RogueRadio };
                classRadios[random.Next(classRadios.Length)].IsChecked = true;

                // Сначала сбрасываем все навыки
                CheckBox[] skillChecks = { SmithingCheck, AlchemyCheck, PotionCheck, LockpickCheck, StealthCheck };
                foreach (var check in skillChecks)
                {
                    if (check != null) check.IsChecked = false;
                }

                // Получаем доступные навыки для выбранного класса
                string selectedClass = GetSelectedClass();
                List<CheckBox> availableSkills = GetAvailableSkillsForClass(selectedClass);

                // Выбираем случайное количество навыков (от 1 до 3) из доступных
                if (availableSkills.Count > 0)
                {
                    int skillCount = random.Next(1, Math.Min(4, availableSkills.Count + 1));
                    var shuffled = availableSkills.OrderBy(x => random.Next()).Take(skillCount);

                    int totalCost = 0;
                    foreach (var check in shuffled)
                    {
                        // Проверяем, не превысит ли лимит
                        if (check != null && totalCost + skillCosts[check] <= maxSkillPoints)
                        {
                            check.IsChecked = true;
                            totalCost += skillCosts[check];
                        }
                    }
                }

                UpdatePointsLeftDisplay();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при случайном выборе: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private List<CheckBox> GetAvailableSkillsForClass(string className)
        {
            List<CheckBox> available = new List<CheckBox>();

            switch (className)
            {
                case "Воин":
                    if (SmithingCheck != null) available.Add(SmithingCheck);
                    break;
                case "Маг":
                    if (AlchemyCheck != null) available.Add(AlchemyCheck);
                    if (PotionCheck != null) available.Add(PotionCheck);
                    break;
                case "Лучник":
                    if (LockpickCheck != null) available.Add(LockpickCheck);
                    if (StealthCheck != null) available.Add(StealthCheck);
                    break;
                case "Вор":
                    if (LockpickCheck != null) available.Add(LockpickCheck);
                    if (StealthCheck != null) available.Add(StealthCheck);
                    break;
            }

            return available;
        }

        private string GetSelectedClass()
        {
            if (WarriorRadio != null && WarriorRadio.IsChecked == true) return "Воин";
            if (MageRadio != null && MageRadio.IsChecked == true) return "Маг";
            if (ArcherRadio != null && ArcherRadio.IsChecked == true) return "Лучник";
            if (RogueRadio != null && RogueRadio.IsChecked == true) return "Вор";
            return "Не выбран";
        }

        private List<string> GetSelectedSkills()
        {
            List<string> skills = new List<string>();
            if (SmithingCheck != null && SmithingCheck.IsChecked == true) skills.Add("Кузнечное дело");
            if (AlchemyCheck != null && AlchemyCheck.IsChecked == true) skills.Add("Алхимия");
            if (PotionCheck != null && PotionCheck.IsChecked == true) skills.Add("Зельеварение");
            if (LockpickCheck != null && LockpickCheck.IsChecked == true) skills.Add("Взлом замков");
            if (StealthCheck != null && StealthCheck.IsChecked == true) skills.Add("Скрытность");
            return skills;
        }
    }
}