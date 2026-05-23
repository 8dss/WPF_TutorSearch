using WPF_TutorSearch.Models;
using WPF_TutorSearch.Repositories;

namespace WPF_TutorSearch.Commands;

public interface IUndoableAction
{
    void Execute();
    void Undo();
}

public class AddTutorAction : IUndoableAction
{
    private readonly ITutorRepository _repo;
    private readonly Tutor _tutor;
    private readonly Action _onRefresh;

    public AddTutorAction(ITutorRepository repo, Tutor tutor, Action onRefresh)
    {
        _repo = repo;
        _tutor = tutor;
        _onRefresh = onRefresh;
    }

    public void Execute()
    {
        _repo.Add(_tutor);
        _onRefresh();
    }

    public void Undo()
    {
        _repo.Delete(_tutor.Id);
        _onRefresh();
    }
}

public class DeleteTutorAction : IUndoableAction
{
    private readonly ITutorRepository _repo;
    private readonly Tutor _tutor;
    private readonly int _index;

    public DeleteTutorAction(ITutorRepository repo, Tutor tutor, int index)
    {
        _repo = repo;
        _tutor = tutor;
        _index = index;
    }

    public void Execute() => _repo.Delete(_tutor.Id);

    public void Undo() => _repo.Insert(_index, _tutor);
}
