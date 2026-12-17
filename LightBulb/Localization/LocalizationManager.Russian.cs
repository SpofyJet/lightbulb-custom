using System.Collections.Generic;

namespace LightBulb.Localization;

public partial class LocalizationManager
{
    private static readonly IReadOnlyDictionary<string, string> RussianLocalization =
        new Dictionary<string, string>
        {
            // Dashboard
            [nameof(SunsetLabel)] = "Закат",
            [nameof(SunriseLabel)] = "Рассвет",
            [nameof(SunsetTransitionTooltip)] =
                "Переход к закату начинается в **{0}** и заканчивается в **{1}**",
            [nameof(SunriseTransitionTooltip)] =
                "Переход к рассвету начинается в **{0}** и заканчивается в **{1}**",
            [nameof(OffsetTooltipHeader)] = "Температура и яркость сейчас сдвинуты вручную:",
            [nameof(TemperatureOffsetLabel)] = "Сдвиг температуры:",
            [nameof(BrightnessOffsetLabel)] = "Сдвиг яркости:",
            [nameof(ClickToResetLabel)] = "Нажмите, чтобы сбросить",
            [nameof(OffsetLabel)] = "сдвиг",
            // Main window
            [nameof(ToggleLightBulbTooltip)] = "Включить или выключить LightBulb",
            [nameof(HideToTrayTooltip)] = "Свернуть LightBulb в трей",
            [nameof(PreviewText)] = "ПРОСМОТР",
            [nameof(StopPreviewTooltip)] = "Остановить просмотр",
            [nameof(StartPreviewTooltip)] = "Показать цикл за сутки",
            [nameof(SettingsText)] = "НАСТРОЙКИ",
            [nameof(OpenSettingsTooltip)] = "Открыть настройки",
            // Settings dialog
            [nameof(ResetButton)] = "СБРОСИТЬ",
            [nameof(ResetTooltip)] = "Вернуть все настройки по умолчанию",
            [nameof(CancelButton)] = "ОТМЕНА",
            [nameof(SaveButton)] = "СОХРАНИТЬ",
            // Settings tabs
            [nameof(GeneralTabName)] = "Основные",
            [nameof(LocationTabName)] = "Место",
            [nameof(AdvancedTabName)] = "Дополнительно",
            [nameof(AppWhitelistTabName)] = "Исключения",
            [nameof(HotkeysTabName)] = "Горячие клавиши",
            // Advanced settings tab
            [nameof(ThemeLabel)] = "Тема",
            [nameof(ThemeTooltip)] = "Тема оформления",
            [nameof(LanguageLabel)] = "Язык",
            [nameof(LanguageTooltip)] = "Язык интерфейса",
            [nameof(StartWithWindowsLabel)] = "Запускать с Windows",
            [nameof(StartWithWindowsTooltip)] = "Запускать LightBulb при входе в Windows",
            [nameof(AutoUpdateLabel)] = "Автообновление",
            [nameof(AutoUpdateTooltip)] = "Скачивать и ставить новые версии автоматически",
            [nameof(DefaultToDayConfigLabel)] = "Дневной режим вместо обычного",
            [nameof(DefaultToDayConfigTooltip)] =
                "Когда LightBulb выключен или на паузе, держать дневные температуру и яркость, а не стандартные цвета монитора",
            [nameof(PauseWhenFullscreenLabel)] = "Пауза в полноэкранном режиме",
            [nameof(PauseWhenFullscreenTooltip)] =
                "Ставить LightBulb на паузу, когда открыто окно во весь экран",
            [nameof(GammaSmoothingLabel)] = "Плавное включение",
            [nameof(GammaSmoothingTooltip)] =
                "Менять цвет плавно при включении и выключении, чтобы глаза успели привыкнуть",
            [nameof(GammaPollingLabel)] = "Удерживать цвет",
            [nameof(GammaPollingTooltip)] =
                "Каждую секунду возвращать цвет, если Windows или игра его сбросили",
            // General settings tab
            [nameof(DayTemperatureLabel)] = "Температура днём:",
            [nameof(DayTemperatureTooltip)] = "Цветовая температура днём",
            [nameof(NightTemperatureLabel)] = "Температура ночью:",
            [nameof(NightTemperatureTooltip)] = "Цветовая температура ночью",
            [nameof(DayBrightnessLabel)] = "Яркость днём:",
            [nameof(DayBrightnessTooltip)] = """
                Яркость днём

                Меняется гамма цветов, а не подсветка монитора.
                Если ноутбук сам подстраивает яркость под освещение, держите обе яркости на 100%.
                """,
            [nameof(NightBrightnessLabel)] = "Яркость ночью:",
            [nameof(NightBrightnessTooltip)] = """
                Яркость ночью

                Меняется гамма цветов, а не подсветка монитора.
                Если ноутбук сам подстраивает яркость под освещение, держите обе яркости на 100%.
                """,
            [nameof(TransitionDurationLabel)] = "Длительность перехода:",
            [nameof(TransitionDurationTooltip)] =
                "Сколько времени занимает переход между дневным и ночным режимом",
            [nameof(TransitionOffsetLabel)] = "Сдвиг перехода:",
            [nameof(TransitionOffsetTooltip)] =
                "Насколько раньше или позже рассвета и заката начинается переход",
            // Location settings tab
            [nameof(SolarConfigLabel)] = "Рассвет и закат:",
            [nameof(ManualLabel)] = "Вручную",
            [nameof(ManualTooltip)] = "Задать время рассвета и заката вручную",
            [nameof(LocationBasedLabel)] = "По месту",
            [nameof(LocationBasedTooltip)] =
                "Указать город или координаты и считать рассвет и закат автоматически",
            [nameof(SunriseTimeLabel)] = "Рассвет:",
            [nameof(SunsetTimeLabel)] = "Закат:",
            [nameof(YourLocationLabel)] = "Ваше место:",
            [nameof(LocationQueryTooltip)] = """
                Укажите город или координаты

                Например:
                **55.75, 37.62**
                **55.75°N, 37.62°E**
                **Москва**
                **Казань, Россия**
                """,
            [nameof(SetLocationTooltip)] = "Сохранить место",
            [nameof(LocationErrorText)] = "Не удалось найти место, попробуйте ещё раз",
            // Hot key settings tab
            [nameof(ToggleLightBulbHotkeyLabel)] = "Вкл/выкл LightBulb",
            [nameof(ToggleLightBulbHotkeyTooltip)] = "Клавиши для включения и выключения LightBulb",
            [nameof(ToggleWindowLabel)] = "Показать/скрыть окно",
            [nameof(ToggleWindowHotkeyTooltip)] =
                "Клавиши, чтобы показать или скрыть окно LightBulb",
            [nameof(IncreaseTemperatureOffsetLabel)] = "Холоднее",
            [nameof(IncreaseTemperatureOffsetTooltip)] = "Клавиши, чтобы сделать цвет холоднее",
            [nameof(DecreaseTemperatureOffsetLabel)] = "Теплее",
            [nameof(DecreaseTemperatureOffsetTooltip)] = "Клавиши, чтобы сделать цвет теплее",
            [nameof(IncreaseBrightnessOffsetLabel)] = "Ярче",
            [nameof(IncreaseBrightnessOffsetTooltip)] = "Клавиши, чтобы прибавить яркость",
            [nameof(DecreaseBrightnessOffsetLabel)] = "Темнее",
            [nameof(DecreaseBrightnessOffsetTooltip)] = "Клавиши, чтобы убавить яркость",
            [nameof(ResetOffsetLabel)] = "Сбросить сдвиг",
            [nameof(ResetOffsetHotkeyTooltip)] =
                "Клавиши, чтобы вернуть температуру и яркость к настройкам",
            // Application whitelist settings tab
            [nameof(AppWhitelistLabel)] = "Исключения",
            [nameof(RefreshAppsTooltip)] = "Обновить список запущенных программ",
            [nameof(PauseForWhitelistedTooltip)] =
                "Ставить LightBulb на паузу, когда открыта одна из выбранных программ",
            // Tray icon context menu
            [nameof(TrayShowMenuItem)] = "Показать",
            [nameof(TrayHideMenuItem)] = "Скрыть",
            [nameof(TraySettingsMenuItem)] = "Настройки",
            [nameof(TrayEnableMenuItem)] = "Включить",
            [nameof(TrayDisableMenuItem)] = "Выключить",
            [nameof(TrayDisableTemporarilyMenuItem)] = "Выключить…",
            [nameof(TrayDisableUntilSunriseMenuItem)] = "До рассвета",
            [nameof(TrayDisableFor1DayMenuItem)] = "На сутки",
            [nameof(TrayDisableFor12HoursMenuItem)] = "На 12 часов",
            [nameof(TrayDisableFor6HoursMenuItem)] = "На 6 часов",
            [nameof(TrayDisableFor3HoursMenuItem)] = "На 3 часа",
            [nameof(TrayDisableFor1HourMenuItem)] = "На час",
            [nameof(TrayDisableFor30MinutesMenuItem)] = "На 30 минут",
            [nameof(TrayDisableFor15MinutesMenuItem)] = "На 15 минут",
            [nameof(TrayDisableFor5MinutesMenuItem)] = "На 5 минут",
            [nameof(TrayDisableFor1MinuteMenuItem)] = "На минуту",
            [nameof(TrayExitMenuItem)] = "Выход",
            [nameof(TrayTooltipDisabled)] = "Выключен",
            // Dialog messages
            [nameof(UpdateAvailableTitle)] = "Есть обновление",
            [nameof(UpdateAvailableMessage)] = """
                Скачана новая версия {0} v{1}.
                Установить сейчас?
                """,
            [nameof(InstallButton)] = "УСТАНОВИТЬ",
            [nameof(CloseButton)] = "ЗАКРЫТЬ",
            [nameof(UnstableBuildTitle)] = "Тестовая сборка",
            [nameof(UnstableBuildMessage)] = """
                Это тестовая сборка {0}, в ней могут быть ошибки.

                Автообновление в тестовых сборках выключено. Стабильную версию скачайте вручную.
                """,
            [nameof(SeeReleasesButton)] = "К ВЕРСИЯМ",
            [nameof(LimitedGammaRangeTitle)] = "Ограничение тёплых цветов",
            [nameof(LimitedGammaRangeMessage)] = """
                Windows не даёт {0} делать цвета слишком тёплыми: часть настроек может не работать.

                Нажмите ИСПРАВИТЬ, чтобы снять ограничение. Может понадобиться разрешение администратора.
                """,
            [nameof(FixButton)] = "ИСПРАВИТЬ",
            [nameof(WelcomeTitle)] = "Добро пожаловать",
            [nameof(WelcomeMessage)] = """
                {0} установлен.
                Укажите время рассвета и заката или свой город, чтобы экран теплел вовремя.

                Нажмите OK, чтобы открыть настройки.
                """,
            [nameof(OkButton)] = "OK",
        };
}
