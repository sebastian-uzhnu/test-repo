## CsvFileRepository

The file currently works with structs, and because of that, it cannot properly return null, as it's not a reference-type
object. To avoid making it harder and changing everything to classes, we can use a custom ToObject function that
transforms the struct into a reference type.

```cs
public object? ToObject()
{
return IsValid() ? this : null;
}
```

However, we also need to use a custom IsValid function to define a way to validate the entity:

```cs
public bool IsValid()
{
    return !String.IsNullOrEmpty(Id.ToString())
        && !String.IsNullOrEmpty(Key)
        && !String.IsNullOrEmpty(Value);
}
```

So for now, we are not going to make it harder and will only implement IsValid and use it everywhere for null checking.
Ideally, CsvFileRepository should only work with reference types by restricting it with `T where : class`.

---
CsvFileRepository
Файл наразі працює з структурами, і через це він не може коректно повертати null, оскільки це не об'єкт посилання. Щоб
не ускладнювати процес і не змінювати все на класи, ми можемо використовувати користувацьку функцію ToObject, яка
перетворює структуру на тип посилання.

```cs
public object? ToObject()
{
    return IsValid() ? this : null;
}
```

Проте, нам також потрібно використовувати користувацьку функцію IsValid, щоб визначити спосіб перевірки валідності
сутності:

```cs
public bool IsValid()
{
    return !String.IsNullOrEmpty(Id.ToString())
        && !String.IsNullOrEmpty(Key)
        && !String.IsNullOrEmpty(Value);
}
````

Тож наразі ми не будемо ускладнювати процес і лише реалізуємо IsValid, використовуючи його для перевірки на null.
Ідеально, CsvFileRepository має працювати тільки з посилальними типима, обмежуючи це через `T where : class`.

# Sign out

A good approach to sort of start a new app would be something like this

```cs
// Start new instance of the app
System.Diagnostics.Process.Start(Environment.ProcessPath);
        
// Exit the current instance
Environment.Exit(0);
```