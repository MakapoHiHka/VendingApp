using System;
using System.Collections.Generic;
using System.Linq;
using WpfApp1Api2.Models;

namespace WpfApp1Api2.Services
{
    /// <summary>
    /// Сервис валидации данных перед отправкой на сервер
    /// </summary>
    public static class ValidationService
    {
        /// <summary>
        /// Валидирует запрос на создание/обновление торгового автомата
        /// Возвращает список ошибок (пустой = всё ок)
        /// </summary>
        public static List<string> ValidateVendingMachine(VendingMachine.VendingMachineRequest request)
        {
            var errors = new List<string>();

            // === 1. Обязательные строковые поля (@NotBlank) ===
            if (string.IsNullOrWhiteSpace(request.Location))
                errors.Add("Местоположение аппарата обязательно");

            if (string.IsNullOrWhiteSpace(request.Model))
                errors.Add("Модель аппарата обязательна");

            if (string.IsNullOrWhiteSpace(request.SerialNumber))
                errors.Add("Серийный номер обязателен");

            if (string.IsNullOrWhiteSpace(request.InventoryNumber))
                errors.Add("Инвентарный номер обязателен");

            if (string.IsNullOrWhiteSpace(request.Manufacturer))
                errors.Add("Фирма-изготовитель обязательна");

            if (string.IsNullOrWhiteSpace(request.LastVerifiedByEmployee))
                errors.Add("ФИО проверяющего сотрудника обязательно");

            // === 2. Перечисления (@NotNull + Enum) ===
            if (string.IsNullOrWhiteSpace(request.Type) ||
                !new[] { "CARD", "CASH", "BOTH" }.Contains(request.Type.ToUpper()))
                errors.Add("Неверный тип оплаты (должен быть: CARD, CASH или BOTH)");

            if (string.IsNullOrWhiteSpace(request.Status) ||
                !new[] { "WORKING", "BROKEN", "UNDER_MAINTENANCE" }.Contains(request.Status.ToUpper()))
                errors.Add("Неверный статус аппарата");

            if (string.IsNullOrWhiteSpace(request.CountryOfOrigin) ||
                !new[] { "RU", "CN", "US", "DE", "JP", "KR", "OTHER" }.Contains(request.CountryOfOrigin.ToUpper()))
                errors.Add("Неверная страна производства");

            // === 3. Числовые поля ===
            // 1.d: totalIncome >= 0
            if (request.TotalIncome < 0)
                errors.Add("Совокупный доход не может быть отрицательным");

            // 1.k: verificationIntervalMonths >= 1
            if (request.VerificationIntervalMonths < 1)
                errors.Add("Межповерочный интервал должен быть не менее 1 месяца");

            // 1.l: resourceHours > 0
            if (request.ResourceHours <= 0)
                errors.Add("Ресурс аппарата должен быть положительным числом");

            // 1.n: maintenanceDurationHours 1..20
            if (request.MaintenanceDurationHours < 1)
                errors.Add("Минимальное время обслуживания: 1 час");
            if (request.MaintenanceDurationHours > 20)
                errors.Add("Максимальное время обслуживания: 20 часов");

            // === 4. Даты ===
            var today = DateTime.Today;
            var manufactureDate = request.ManufactureDate.Date;
            var commissioningDate = request.CommissioningDate.Date;
            var inventoryDate = request.InventoryDate.Date;

            // 1.h: manufactureDate <= today (@PastOrPresent)
            if (manufactureDate > today)
                errors.Add("Дата изготовления не может быть в будущем");

            // 1.i: commissioningDate >= manufactureDate AND <= today
            if (commissioningDate < manufactureDate)
                errors.Add("Дата ввода в эксплуатацию не может быть раньше даты изготовления");
            if (commissioningDate > today)
                errors.Add("Дата ввода в эксплуатацию не может быть в будущем");

            // 1.q: inventoryDate >= manufactureDate AND <= today
            if (inventoryDate < manufactureDate)
                errors.Add("Дата инвентаризации не может быть раньше даты изготовления");
            if (inventoryDate > today)
                errors.Add("Дата инвентаризации не может быть в будущем");

            // 1.j: lastVerificationDate (если указана) >= manufactureDate AND <= today
            if (request.LastVerificationDate.HasValue)
            {
                var lastVerif = request.LastVerificationDate.Value.Date;
                if (lastVerif < manufactureDate)
                    errors.Add("Дата последней поверки не может быть раньше даты изготовления");
                if (lastVerif > today)
                    errors.Add("Дата последней поверки не может быть в будущем");
            }

            // 1.m: nextMaintenanceDate (если указана) > today (@Future)
            if (request.NextMaintenanceDate.HasValue &&
                request.NextMaintenanceDate.Value.Date <= today)
                errors.Add("Дата следующего обслуживания должна быть в будущем");

            // === 5. Уникальные поля (предварительная проверка формата) ===
            // Серийный и инвентарный номера: минимум 3 символа, без спецсимволов кроме дефиса
            if (request.SerialNumber.Length < 3)
                errors.Add("Серийный номер должен содержать минимум 3 символа");

            if (request.InventoryNumber.Length < 3)
                errors.Add("Инвентарный номер должен содержать минимум 3 символа");

            // Простая проверка на недопустимые символы
            if (System.Text.RegularExpressions.Regex.IsMatch(request.SerialNumber, @"[^a-zA-Z0-9\-]"))
                errors.Add("Серийный номер может содержать только латинские буквы, цифры и дефис");

            if (System.Text.RegularExpressions.Regex.IsMatch(request.InventoryNumber, @"[^a-zA-Z0-9\-]"))
                errors.Add("Инвентарный номер может содержать только латинские буквы, цифры и дефис");

            return errors;
        }

        /// <summary>
        /// Подсвечивает поле с ошибкой (добавляет красную рамку)
        /// </summary>
        public static void HighlightError(System.Windows.Controls.Control control)
        {
            control.BorderBrush = new System.Windows.Media.SolidColorBrush(
                System.Windows.Media.Colors.Red);
            control.BorderThickness = new System.Windows.Thickness(2);
        }

        /// <summary>
        /// Убирает подсветку ошибки
        /// </summary>
        public static void ClearHighlight(System.Windows.Controls.Control control)
        {
            control.BorderBrush = new System.Windows.Media.SolidColorBrush(
                System.Windows.Media.Color.FromRgb(189, 195, 199)); // #BDC3C7
            control.BorderThickness = new System.Windows.Thickness(1);
        }
    }
}