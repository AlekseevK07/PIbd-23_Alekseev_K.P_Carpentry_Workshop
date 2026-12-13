#include <iostream>
#include <string>
#include <algorithm>
#include <stdexcept>
#include <limits>
#include <vector>

using namespace std;

// --- БЛОК 1: ВСПОМОГАТЕЛЬНЫЕ ФУНКЦИИ ---

// Защита от дурака для ввода системы счисления
int getBase(const string& prompt) {
    int base;
    while (true) {
        cout << prompt;
        if (cin >> base && base >= 2 && base <= 16) return base;
        cout << "[!] Ошибка: введите целое число от 2 до 16.\n";
        cin.clear();
        cin.ignore(numeric_limits<streamsize>::max(), '\n');
    }
}

// Перевод строки в десятичное число (для парсинга ввода)
long long toDec(const string& s, int base) {
    if (s.empty()) throw invalid_argument("Пустая строка.");
    bool neg = false;
    long long res = 0;
    int start = 0;
    string chars = "0123456789ABCDEF";
    if (s[0] == '-') { neg = true; start = 1; }
    if (start >= s.length()) throw invalid_argument("Введен только минус.");

    for (int i = start; i < s.length(); ++i) {
        char c = toupper(s[i]);
        size_t val = chars.find(c);
        if (val == string::npos || val >= (size_t)base) {
            throw invalid_argument("Символ '" + string(1, c) + "' недопустим для " + to_string(base) + "-й системы.");
        }
        if (res > (LLONG_MAX - val) / base) throw overflow_error("Слишком большое число.");
        res = res * base + val;
    }
    return neg ? -res : res;
}

// Перевод десятичного числа в двоичную строку (модуль)
string toBinString(long long num, int minBits = 0) {
    if (num == 0) return string(max(1, minBits), '0');
    unsigned long long n = num < 0 ? -num : num;
    string res = "";
    while (n > 0) {
        res += (n % 2) ? '1' : '0';
        n /= 2;
    }
    reverse(res.begin(), res.end());
    while (res.length() < (size_t)minBits) res = "0" + res;
    return res;
}

// Суммирование двух двоичных строк (побитовое сложение)
string addBinary(string a, string b) {
    string res = "";
    int carry = 0;
    int i = a.length() - 1, j = b.length() - 1;

    while (i >= 0 || j >= 0 || carry) {
        int sum = carry;
        if (i >= 0) sum += a[i--] - '0';
        if (j >= 0) sum += b[j--] - '0';
        res += (sum % 2) ? '1' : '0';
        carry = sum / 2;
    }
    reverse(res.begin(), res.end());
    return res;
}

// --- БЛОК 2: РАБОТА С КОДАМИ (ПК, ОК, ДК) ---

// Формирование прямого кода (ПК) заданной разрядности
string getPC(long long val, int bits) {
    string bin = toBinString(abs(val), bits - 1);
    if (bin.length() > (size_t)(bits - 1)) throw overflow_error("Число не влезает в разрядность.");
    return (val < 0 ? "1" : "0") + string(bits - 1 - bin.length(), '0') + bin;
}

// Формирование обратного кода (ОК)
string getOK(long long val, int bits) {
    string pc = getPC(val, bits);
    if (val >= 0) return pc;
    // Для отрицательных: знак 1, остальное инвертируем
    for (int i = 1; i < bits; ++i) {
        pc[i] = (pc[i] == '0') ? '1' : '0';
    }
    return pc;
}

// Формирование дополнительного кода (ДК)
string getDK(long long val, int bits) {
    if (val >= 0) return getPC(val, bits);
    string ok = getOK(val, bits);
    return addBinary(ok, "1"); // ДК = ОК + 1
}

// Перевод из ДК обратно в десятичное
long long fromDK(const string& dk) {
    if (dk[0] == '0') return stoll(dk, nullptr, 2); // Положительное
    // Отрицательное: инвертируем, прибавляем 1, ставим минус
    string ok = dk;
    for (int i = 1; i < ok.length(); ++i) ok[i] = (ok[i] == '0') ? '1' : '0';
    string pc = addBinary(ok, "1");
    return -stoll(pc.substr(1), nullptr, 2);
}

// --- БЛОК 3: АРИФМЕТИЧЕСКИЕ ОПЕРАЦИИ ---

// Сложение (через ДК)
long long doAdd(long long a, long long b, int bits) {
    string dkA = getDK(a, bits);
    string dkB = getDK(b, bits);
    string res = addBinary(dkA, dkB);
    if (res.length() > (size_t)bits) res = res.substr(1); // Отбрасываем переполнение
    return fromDK(res);
}

// Вычитание (A - B = A + (-B) через ДК)
long long doSub(long long a, long long b, int bits) {
    return doAdd(a, -b, bits);
}

// Умножение (через многократное сложение в ДК)
long long doMul(long long a, long long b, int bits) {
    long long res = 0;
    bool isNeg = (a < 0) != (b < 0);
    long long absA = a < 0 ? -a : a;
    long long absB = b < 0 ? -b : b;

    for (long long i = 0; i < absB; ++i) {
        res = doAdd(res, absA, bits);
    }
    return isNeg ? -res : res;
}

// Деление (через многократное вычитание в ДК)
long long doDiv(long long a, long long b, int bits) {
    if (b == 0) throw runtime_error("Деление на ноль!");
    bool isNeg = (a < 0) != (b < 0);
    long long absA = a < 0 ? -a : a;
    long long absB = b < 0 ? -b : b;
    long long res = 0;

    while (absA >= absB) {
        absA = doSub(absA, absB, bits);
        res++;
    }
    return isNeg ? -res : res;
}

// --- БЛОК 4: КОНВЕРТАЦИЯ ОБРАТНО В СИСТЕМУ СЧИСЛЕНИЯ ---

string fromDecToString(long long num, int base) {
    if (num == 0) return "0";
    bool neg = num < 0;
    unsigned long long n = neg ? -num : num;
    string chars = "0123456789ABCDEF";
    string res = "";
    while (n > 0) {
        res += chars[n % base];
        n /= base;
    }
    reverse(res.begin(), res.end());
    return neg ? "-" + res : res;
}

// --- БЛОК 5: ГЛАВНАЯ ФУНКЦИЯ ---

int main() {
    setlocale(LC_ALL, "Russian");
    cout << "=== Лабораторная работа: Арифметика в двоичной системе ===\n";
    cout << "(Введите 0 в поле системы счисления для выхода)\n";

    while (true) {
        cout << "\n--------------------------------------------------\n";
        try {
            int base = getBase("Введите исходную систему счисления (2-16, или 0 для выхода): ");
            if (base == 0) break;

            string s1, s2;
            cout << "Введите первое число: ";
            cin >> s1;
            cout << "Введите второе число: ";
            cin >> s2;

            long long a = toDec(s1, base);
            long long b = toDec(s2, base);

            // 1. Определяем базовую разрядность
            int maxVal = max(abs(a), abs(b));
            int bits = 8;
            if (maxVal > 127) bits = 16;
            if (maxVal > 32767) bits = 32;
            if (maxVal > 2147483647LL) throw overflow_error("Числа слишком велики для 32-битной сетки.");

            char op;
            cout << "Выберите операцию (+, -, *, /): ";
            cin >> op;

            // 2. КОРРЕКТИРУЕМ РАЗРЯДНОСТЬ ДЛЯ УМНОЖЕНИЯ (до самой операции!)
            if (op == '*') {
                if (bits == 8 && maxVal > 15) bits = 16;
                if (bits == 16 && maxVal > 255) bits = 32;
            }

            // 3. Выполняем операцию с уже правильной разрядностью
            long long resultDec = 0;
            if (op == '+') resultDec = doAdd(a, b, bits);
            else if (op == '-') resultDec = doSub(a, b, bits);
            else if (op == '*') resultDec = doMul(a, b, bits);
            else if (op == '/') resultDec = doDiv(a, b, bits);
            else throw invalid_argument("Неверная операция. Используйте +, -, *, /.");

            // 4. Вывод результатов (второго объявления maxVal и bits больше нет)
            cout << "\n--- РЕЗУЛЬТАТ ---\n";
            cout << "Прямой код: " << getPC(resultDec, bits) << endl;
            cout << "Результат в исходной (" << base << "-й) системе: " << fromDecToString(resultDec, base) << endl;

        }
        catch (const exception& e) {
            cout << "\n[ОШИБКА] " << e.what() << "\n";
        }
        cin.clear();
        cin.ignore(numeric_limits<streamsize>::max(), '\n');
    }

    return 0;
}