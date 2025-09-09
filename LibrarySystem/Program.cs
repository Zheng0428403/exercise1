using System;
using System.Collections.Generic;

// 1. 定义ItemType枚举
public enum ItemType
{
    Novels,
    Magazine,
    TextBook
}

// 2. 创建LibraryItem抽象基类
public abstract class LibraryItem
{
    private readonly int _id;
    private readonly string _title;
    private readonly ItemType _itemType;

    // 属性（只读）
    public int Id => _id;
    public string Title => _title;
    public ItemType Type => _itemType;

    // 构造函数
    public LibraryItem(int id, string title, ItemType itemType)
    {
        _id = id;
        _title = title;
        _itemType = itemType;
    }

    // 抽象方法（子类必须实现）
    public abstract string GetDetails();
}

// 3. 创建Novel类
public class Novel : LibraryItem
{
    private readonly string _author;
    public string Author => _author;

    public Novel(int id, string title, string author) : base(id, title, ItemType.Novels)
    {
        _author = author;
    }

    public override string GetDetails()
    {
        return $"Novel: {Title} by {Author}";
    }
}

// 4. 创建Magazine类
public class Magazine : LibraryItem
{
    private readonly int _issueNumber;
    public int IssueNumber => _issueNumber;

    public Magazine(int id, string title, int issueNumber) : base(id, title, ItemType.Magazine)
    {
        _issueNumber = issueNumber;
    }

    public override string GetDetails()
    {
        return $"Magazine: {Title}, Issue #{IssueNumber}";
    }
}

// 5. 创建TextBook类
public class TextBook : LibraryItem
{
    private readonly string _publisher;
    public string Publisher => _publisher;

    public TextBook(int id, string title, string publisher) : base(id, title, ItemType.TextBook)
    {
        _publisher = publisher;
    }

    public override string GetDetails()
    {
        return $"TextBook: {Title} published by {Publisher}";
    }
}

// 6. 创建Member类
public class Member
{
    private readonly string _name;
    private readonly List<LibraryItem> _borrowedItems;

    public string Name => _name;
    public List<LibraryItem> BorrowedItems => _borrowedItems;

    public Member(string name)
    {
        _name = name;
        _borrowedItems = new List<LibraryItem>();
    }

    public string BorrowItem(LibraryItem item)
    {
        if (_borrowedItems.Count >= 3)
        {
            return "You cannot borrow more than 3 items.";
        }

        _borrowedItems.Add(item);
        return $"{item.Title} has been added to {Name}'s list of borrowed books.";
    }

    public string ReturnItem(LibraryItem item)
    {
        if (_borrowedItems.Contains(item))
        {
            _borrowedItems.Remove(item);
            return $"{item.Title} has been successfully returned.";
        }
        else
        {
            return "The item was not in the list of borrowed items.";
        }
    }

    public List<LibraryItem> GetBorrowedItems()
    {
        return _borrowedItems;
    }
}

// 7. 创建LibraryManager类
public class LibraryManager
{
    private readonly List<LibraryItem> _catalog;
    private readonly List<Member> _members;

    public LibraryManager()
    {
        _catalog = new List<LibraryItem>();
        _members = new List<Member>();
    }

    public void AddItem(LibraryItem item)
    {
        _catalog.Add(item);
    }

    public void RegisterMember(Member member)
    {
        _members.Add(member);
    }

    public void ShowCatalog()
    {
        Console.WriteLine("Library Catalog:");
        foreach (var item in _catalog)
        {
            Console.WriteLine(item.GetDetails());
        }
        Console.WriteLine();
    }

    public LibraryItem? FindItemById(int id)
    {
        return _catalog.Find(i => i.Id == id);
    }

    public Member? FindMemberByName(string name)
    {
        return _members.Find(m => m.Name == name);
    }
}

// 8. 主程序
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== Library Management System ===\n");
        
        // 创建LibraryManager对象
        LibraryManager library = new LibraryManager();

        // 添加各种类型的项目
        library.AddItem(new Novel(1, "Pride and Prejudice", "Jane Austen"));
        library.AddItem(new Magazine(2, "National Geographic", 256));
        library.AddItem(new TextBook(3, "Introduction to Algorithms", "MIT Press"));
        library.AddItem(new Novel(4, "1984", "George Orwell"));

        // 创建会员
        Member alice = new Member("Alice");
        Member bob = new Member("Bob");

        // 注册会员
        library.RegisterMember(alice);
        library.RegisterMember(bob);

        // 显示目录
        library.ShowCatalog();

        // Alice借阅项目
        Console.WriteLine("=== Testing Borrow Function ===\n");
        
        var item1 = library.FindItemById(1);
        if (item1 != null)
        {
            Console.WriteLine(alice.BorrowItem(item1));
        }

        var item2 = library.FindItemById(2);
        if (item2 != null)
        {
            Console.WriteLine(alice.BorrowItem(item2));
        }

        var item3 = library.FindItemById(3);
        if (item3 != null)
        {
            Console.WriteLine(alice.BorrowItem(item3));
        }

        // 尝试借阅第四个项目（应该失败）
        var item4 = library.FindItemById(4);
        if (item4 != null)
        {
            Console.WriteLine(alice.BorrowItem(item4));
        }

        // 显示Alice借阅的项目
        Console.WriteLine($"\nAlice's borrowed items:");
        foreach (var item in alice.GetBorrowedItems())
        {
            Console.WriteLine($"- {item.GetDetails()}");
        }

        // 归还一个项目
        Console.WriteLine("\n=== Testing Return Function ===\n");
        if (item1 != null)
        {
            Console.WriteLine(alice.ReturnItem(item1));
        }

        // 再次尝试借阅第四个项目（现在应该成功）
        if (item4 != null)
        {
            Console.WriteLine(alice.BorrowItem(item4));
        }

        // 显示更新后的借阅列表
        Console.WriteLine($"\nAlice's borrowed items after changes:");
        foreach (var item in alice.GetBorrowedItems())
        {
            Console.WriteLine($"- {item.GetDetails()}");
        }
        
        Console.WriteLine("\n=== Program Completed ===");
        Console.WriteLine("Press any key to exit...");
        Console.ReadKey();
    }
}
