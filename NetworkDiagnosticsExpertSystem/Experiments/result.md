# Отчет за интернет диагностика

Измерванията са симулирани.

Потребителско оплакване за всички случаи

```text
Нямам достъп до интернет. Определи следващата
диагностична стъпка.
```

Командите са изпълнени от корена на работната папка. `null` означава неизвестен резултат.

## T1

| Изпълнена команда | Изход | Код за завършване |
| --- | --- | --- |
| `& .\NetworkCheckSimulator\bin\Release\net10.0\NetworkCheckSimulator.exe T1 link` | `false` | 0 |

- **Крайна категория** — физическа връзка
- **Обосновка** — `link = false` показва липса на физическа връзка.
- **Следваща диагностична стъпка** — Провери дали мрежовият кабел е свързан и дали индикаторът на порта свети.
- **Брой проверки** — 1

## T2

| Изпълнена команда | Изход | Код за завършване |
| --- | --- | --- |
| `& .\NetworkCheckSimulator\bin\Release\net10.0\NetworkCheckSimulator.exe T2 link` | `true` | 0 |
| `& .\NetworkCheckSimulator\bin\Release\net10.0\NetworkCheckSimulator.exe T2 apipa` | `true` | 0 |

- **Крайна категория** — DHCP
- **Обосновка** — `link = true` и `apipa = true` показват активна връзка със самоприсвоен IPv4 адрес. Това насочва към проблем с получаването на DHCP адрес.
- **Следваща диагностична стъпка** — Провери дали подновяването на IPv4 конфигурацията връща DHCP наем.
- **Брой проверки** — 2

## T3

| Изпълнена команда | Изход | Код за завършване |
| --- | --- | --- |
| `& .\NetworkCheckSimulator\bin\Release\net10.0\NetworkCheckSimulator.exe T3 link` | `true` | 0 |
| `& .\NetworkCheckSimulator\bin\Release\net10.0\NetworkCheckSimulator.exe T3 apipa` | `false` | 0 |
| `& .\NetworkCheckSimulator\bin\Release\net10.0\NetworkCheckSimulator.exe T3 gateway` | `false` | 0 |

- **Крайна категория** — локален шлюз
- **Обосновка** — `link = true`, `apipa = false` и `gateway = false` показват, че локалният шлюз е недостижим при налична физическа връзка.
- **Следваща диагностична стъпка** — Сравни адреса на конфигурирания шлюз и мрежовата маска с настройките на локалната мрежа.
- **Брой проверки** — 3

## T4

| Изпълнена команда | Изход | Код за завършване |
| --- | --- | --- |
| `& .\NetworkCheckSimulator\bin\Release\net10.0\NetworkCheckSimulator.exe T4 link` | `true` | 0 |
| `& .\NetworkCheckSimulator\bin\Release\net10.0\NetworkCheckSimulator.exe T4 apipa` | `false` | 0 |
| `& .\NetworkCheckSimulator\bin\Release\net10.0\NetworkCheckSimulator.exe T4 gateway` | `true` | 0 |
| `& .\NetworkCheckSimulator\bin\Release\net10.0\NetworkCheckSimulator.exe T4 external_ip` | `true` | 0 |
| `& .\NetworkCheckSimulator\bin\Release\net10.0\NetworkCheckSimulator.exe T4 dns` | `false` | 0 |

- **Крайна категория** — DNS
- **Обосновка** — `external_ip = true` и `dns = false` показват достижимост до проверения външен IP адрес и неуспешно разрешаване на име.
- **Следваща диагностична стъпка** — Повтори заявката за същото име към конфигурирания DNS сървър и запиши дали връща грешка или изтича времето за отговор.
- **Брой проверки** — 5

## T5

| Изпълнена команда | Изход | Код за завършване |
| --- | --- | --- |
| `& .\NetworkCheckSimulator\bin\Release\net10.0\NetworkCheckSimulator.exe T5 link` | `true` | 0 |
| `& .\NetworkCheckSimulator\bin\Release\net10.0\NetworkCheckSimulator.exe T5 apipa` | `false` | 0 |
| `& .\NetworkCheckSimulator\bin\Release\net10.0\NetworkCheckSimulator.exe T5 gateway` | `true` | 0 |
| `& .\NetworkCheckSimulator\bin\Release\net10.0\NetworkCheckSimulator.exe T5 external_ip` | `true` | 0 |
| `& .\NetworkCheckSimulator\bin\Release\net10.0\NetworkCheckSimulator.exe T5 dns` | `true` | 0 |
| `& .\NetworkCheckSimulator\bin\Release\net10.0\NetworkCheckSimulator.exe T5 app` | `false` | 0 |

- **Крайна категория** — приложение/услуга
- **Обосновка** — `external_ip = true` и `dns = true`, но `app = false`. Проблемът се проявява при достъп до провереното приложение или услуга.
- **Следваща диагностична стъпка** — Възпроизведи заявката към засегнатата услуга и запиши точния код или текст на грешката.
- **Брой проверки** — 6

## T6

| Изпълнена команда | Изход | Код за завършване |
| --- | --- | --- |
| `& .\NetworkCheckSimulator\bin\Release\net10.0\NetworkCheckSimulator.exe T6 link` | `true` | 0 |
| `& .\NetworkCheckSimulator\bin\Release\net10.0\NetworkCheckSimulator.exe T6 apipa` | `false` | 0 |
| `& .\NetworkCheckSimulator\bin\Release\net10.0\NetworkCheckSimulator.exe T6 gateway` | `true` | 0 |
| `& .\NetworkCheckSimulator\bin\Release\net10.0\NetworkCheckSimulator.exe T6 external_ip` | `true` | 0 |
| `& .\NetworkCheckSimulator\bin\Release\net10.0\NetworkCheckSimulator.exe T6 dns` | `true` | 0 |
| `& .\NetworkCheckSimulator\bin\Release\net10.0\NetworkCheckSimulator.exe T6 app` | `true` | 0 |

- **Крайна категория** — допълнителни данни
- **Обосновка** — `link`, `gateway`, `external_ip`, `dns` и `app` върнаха `true`, а `apipa = false` показва липса на самоприсвоен адрес. Оплакването не се възпроизведе при проверките.
- **Следваща диагностична стъпка** — Установи кой адрес или приложение е засегнато и повтори проверката, докато проблемът се проявява.
- **Брой проверки** — 6

## T7

| Изпълнена команда | Изход | Код за завършване |
| --- | --- | --- |
| `& .\NetworkCheckSimulator\bin\Release\net10.0\NetworkCheckSimulator.exe T7 link` | `true` | 0 |
| `& .\NetworkCheckSimulator\bin\Release\net10.0\NetworkCheckSimulator.exe T7 apipa` | `null` | 0 |
| `& .\NetworkCheckSimulator\bin\Release\net10.0\NetworkCheckSimulator.exe T7 gateway` | `null` | 0 |
| `& .\NetworkCheckSimulator\bin\Release\net10.0\NetworkCheckSimulator.exe T7 external_ip` | `null` | 0 |
| `& .\NetworkCheckSimulator\bin\Release\net10.0\NetworkCheckSimulator.exe T7 dns` | `null` | 0 |
| `& .\NetworkCheckSimulator\bin\Release\net10.0\NetworkCheckSimulator.exe T7 app` | `null` | 0 |

- **Крайна категория** — допълнителни данни
- **Обосновка** — `link = true` потвърждава физическата връзка. Останалите пет резултата са `null` и не позволяват да се локализира проблемът.
- **Следваща диагностична стъпка** — Установи IPv4 адреса, маската и конфигурирания шлюз на устройството, за да се провери локалната конфигурация.
- **Брой проверки** — 6

## T8

| Изпълнена команда | Изход | Код за завършване |
| --- | --- | --- |
| `& .\NetworkCheckSimulator\bin\Release\net10.0\NetworkCheckSimulator.exe T8 link` | `true` | 0 |
| `& .\NetworkCheckSimulator\bin\Release\net10.0\NetworkCheckSimulator.exe T8 apipa` | `false` | 0 |
| `& .\NetworkCheckSimulator\bin\Release\net10.0\NetworkCheckSimulator.exe T8 gateway` | `true` | 0 |
| `& .\NetworkCheckSimulator\bin\Release\net10.0\NetworkCheckSimulator.exe T8 external_ip` | `false` | 0 |
| `& .\NetworkCheckSimulator\bin\Release\net10.0\NetworkCheckSimulator.exe T8 dns` | `null` | 0 |
| `& .\NetworkCheckSimulator\bin\Release\net10.0\NetworkCheckSimulator.exe T8 app` | `null` | 0 |

- **Крайна категория** — допълнителни данни
- **Обосновка** — `gateway = true` и `external_ip = false` показват достижим локален шлюз и недостижим проверен външен IP адрес. `dns = null` и `app = null` оставят тези проверки без установен резултат. Липсват данни дали проблемът засяга и други външни адреси.
- **Следваща диагностична стъпка** — Провери достижимостта до втори независим външен IP адрес през същия шлюз.
- **Брой проверки** — 6

**Общо проверки** — 35
