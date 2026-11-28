// using Core.Abstractions;
// using Core.Domain;
// using System.Collections.Concurrent;

// namespace Core.Storage;

// /// <summary>
// /// Сховище в оперативній пам'яті.
// /// Дані зникають після завершення роботи програми.
// /// </summary>
// public sealed class InMemoryCatalogStore : ICatalogStore
// {
//     private readonly Dictionary<string, Product> _items;

//     public InMemoryCatalogStore(IEnumerable<Product>? seed = null)
//     {
//         // Ініціалізуємо словник. Якщо seed == null, використовуємо порожню колекцію.
//         _items = (seed ?? []).ToDictionary(p => p.Id, StringComparer.OrdinalIgnoreCase);
//     }

//     public IReadOnlyList<Product> List() => _items.Values.ToList();

//     public Product? GetById(string id) => _items.GetValueOrDefault(id);

//     public void Add(Product item)
//     {
//         ArgumentNullException.ThrowIfNull(item);
//         if (_items.ContainsKey(item.Id))
//             throw new InvalidOperationException($"Запис з id={item.Id} уже існує.");
        
//         _items.Add(item.Id, item);
//     }

//     public void Update(Product item) => _items[item.Id] = item;

//     public bool Remove(string id) => _items.Remove(id);
// }





// using System.Collections.Concurrent;
// using Core.Abstractions;
// using Core.Domain;

// namespace Core.Storage;

// public sealed class InMemoryCatalogStore : ICatalogStore
// {
//     // Використовуємо ConcurrentDictionary для потокобезпеки (бо реєструємо як Singleton)
//     private readonly ConcurrentDictionary<string, Product> _items = new(StringComparer.OrdinalIgnoreCase);

//     public IReadOnlyList<Product> List() => _items.Values.ToList();

//     public Product? GetById(string id) => _items.GetValueOrDefault(id);

//     public void Add(Product item)
//     {
//         ArgumentNullException.ThrowIfNull(item);
        
//         // TryAdd повертає false, якщо такий ключ уже є
//         if (!_items.TryAdd(item.Id, item))
//             throw new InvalidOperationException($"Запис з id={item.Id} уже існує.");
//     }

//     public void Update(Product item)
//     {
//         ArgumentNullException.ThrowIfNull(item);
//         _items[item.Id] = item;
//     }

//     public bool Remove(string id)
//     {
//         // TryRemove повертає true, якщо елемент було успішно видалено
//         return _items.TryRemove(id, out _);
//     }
// }






using System.Collections.Concurrent;
using Core.Abstractions;
using Core.Domain;

namespace Core.Storage;

public sealed class InMemoryCatalogStore : ICatalogStore
{
    private readonly ConcurrentDictionary<string, Product> _items = new(StringComparer.OrdinalIgnoreCase);

    // >>> ДОДАЙТЕ ЦЕЙ КОНСТРУКТОР ДЛЯ CLI <<<
    public InMemoryCatalogStore(IEnumerable<Product> initialItems)
    {
        foreach (var item in initialItems)
        {
            _items.TryAdd(item.Id, item);
        }
    }

    // >>> А ЦЕЙ ЗАЛИШТЕ ДЛЯ API (він створює порожнє сховище) <<<
    public InMemoryCatalogStore() 
    {
    }

    public IReadOnlyList<Product> List() => _items.Values.ToList();

    public Product? GetById(string id) => _items.GetValueOrDefault(id);

    public void Add(Product item)
    {
        ArgumentNullException.ThrowIfNull(item);
        if (!_items.TryAdd(item.Id, item))
            throw new InvalidOperationException($"Запис з id={item.Id} уже існує.");
    }

    public void Update(Product item)
    {
        ArgumentNullException.ThrowIfNull(item);
        _items[item.Id] = item;
    }

    public bool Remove(string id)
    {
        return _items.TryRemove(id, out _);
    }
}