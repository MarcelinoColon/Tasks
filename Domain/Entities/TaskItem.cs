using Domain.Enums;

namespace Domain.Entities;

public class TaskItem
{
    private Guid _id;
    private string _name = string.Empty;
    private string _data = string.Empty;
    private TaskType _type;

    public TaskItem(Guid id, string name, bool status, string data, TaskType type)
    {
        Id = id;
        Name = name;
        Status = status;
        Data = data;
        Type = type;
    }

    public Guid Id
    {
        get => _id;
        set
        {
            if (value == Guid.Empty)
                throw new ArgumentException("Id cannot be empty.", nameof(Id));

            _id = value;
        }
    }

    public string Name
    {
        get => _name;
        set
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(value, nameof(Name));
            _name = value;
        }
    }

    public bool Status { get; set; }

    public string Data
    {
        get => _data;
        set
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(value, nameof(Data));
            _data = value;
        }
    }

    public TaskType Type
    {
        get => _type;
        set
        {
            if (!Enum.IsDefined(value))
                throw new ArgumentOutOfRangeException(nameof(Type), value, "The task type is not defined.");

            _type = value;
        }
    }
}
