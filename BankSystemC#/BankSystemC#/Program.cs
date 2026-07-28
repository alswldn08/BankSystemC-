using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Json;

internal class Program
{
    const string FileName = "bank_data.json";

    static BankData bankData = new BankData();

    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        LoadData();

        while (true)
        {
            Console.Clear();

            Console.WriteLine("========================");
            Console.WriteLine("은행 계좌 관리 프로그램");
            Console.WriteLine("========================");
            Console.WriteLine();
            Console.WriteLine("1. 입금");
            Console.WriteLine("2. 출금");
            Console.WriteLine("3. 잔액 조회");
            Console.WriteLine("4. 거래 내역 조회");
            Console.WriteLine("5. 종료");
            Console.WriteLine();
            Console.Write("메뉴 선택 : ");

            string input = Console.ReadLine();

            switch (input)
            {
                case "1":
                    Deposit();
                    break;

                case "2":
                    Withdraw();
                    break;

                case "3":
                    ShowBalance();
                    break;

                case "4":
                    ShowHistory();
                    break;

                case "5":
                    SaveData();
                    Console.WriteLine("프로그램을 종료합니다.");
                    return;

                default:
                    Console.WriteLine("올바른 메뉴 번호를 입력해주세요.");
                    Pause();
                    break;
            }
        }
    }

    // 입금
    static void Deposit()
    {
        Console.Clear();
        Console.Write("입금 금액 : ");

        int amount = ReadAmount();

        if (amount == -1)
        {
            Pause();
            return;
        }

        bankData.Balance += amount;

        bankData.History.Add(new Transaction
        {
            Date = DateTime.Now,
            Type = "입금",
            Amount = amount
        });

        SaveData();

        Console.WriteLine($"{amount:N0}원이 입금되었습니다.");
        Pause();
    }

    // 출금
    static void Withdraw()
    {
        Console.Clear();
        Console.Write("출금 금액 : ");

        int amount = ReadAmount();

        if (amount == -1)
        {
            Pause();
            return;
        }

        if (amount > bankData.Balance)
        {
            Console.WriteLine("현재 잔액이 부족합니다.");
            Pause();
            return;
        }

        bankData.Balance -= amount;

        bankData.History.Add(new Transaction
        {
            Date = DateTime.Now,
            Type = "출금",
            Amount = amount
        });

        SaveData();

        Console.WriteLine($"{amount:N0}원이 출금되었습니다.");
        Pause();
    }

    // 금액 확인
    static int ReadAmount()
    {
        string input = Console.ReadLine();

        if (!int.TryParse(input, out int amount))
        {
            Console.WriteLine("금액은 정수로 입력해주세요.");
            return -1;
        }

        if (amount <= 0)
        {
            Console.WriteLine("금액은 0보다 커야 합니다.");
            return -1;
        }

        return amount;
    }

    // 잔액 조회
    static void ShowBalance()
    {
        Console.Clear();

        Console.WriteLine("현재 잔액");
        Console.WriteLine($"{bankData.Balance:N0}원");

        Pause();
    }

    // 거래 내역 조회
    static void ShowHistory()
    {
        Console.Clear();

        if (bankData.History.Count == 0)
        {
            Console.WriteLine("거래 내역이 없습니다.");
            Pause();
            return;
        }

        foreach (Transaction transaction in bankData.History)
        {
            Console.WriteLine(
                $"[{transaction.Date:yyyy-MM-dd HH:mm:ss}]");

            Console.WriteLine(transaction.Type);
            Console.WriteLine($"{transaction.Amount:N0}원");
            Console.WriteLine("----------------------------");
        }

        Pause();
    }

    // 종료(데이터 저장)
    static void SaveData()
    {
        try
        {
            string json = JsonSerializer.Serialize(
                bankData,
                new JsonSerializerOptions
                {
                    WriteIndented = true
                });

            File.WriteAllText(FileName, json);
        }
        catch
        {
            Console.WriteLine("데이터 저장 중 오류가 발생했습니다.");
        }
    }

    // 데이터 불러오기
    static void LoadData()
    {
        if (!File.Exists(FileName))
        {
            bankData = new BankData();
            return;
        }

        try
        {
            string json = File.ReadAllText(FileName);

            BankData loadedData =
                JsonSerializer.Deserialize<BankData>(json);

            if (loadedData != null)
            {
                bankData = loadedData;
            }
            else
            {
                bankData = new BankData();
            }
        }
        catch
        {
            Console.WriteLine(
                "저장 파일이 손상되어 초기 데이터로 시작합니다.");

            bankData = new BankData();
            Pause();
        }
    }

    // 예외 처리
    static void Pause()
    {
        Console.WriteLine();
        Console.WriteLine("Enter 키를 누르면 계속합니다.");
        Console.ReadLine();
    }
}

internal class BankData
{
    public int Balance { get; set; }

    public List<Transaction> History { get; set; }
        = new List<Transaction>();
}

internal class Transaction
{
    public DateTime Date { get; set; }

    public string Type { get; set; } = "";

    public int Amount { get; set; }
}