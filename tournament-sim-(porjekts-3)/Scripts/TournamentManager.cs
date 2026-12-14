
using Godot;
using System.Collections.Generic;

public partial class TournamentManager : Node
{
	private List<Participant> party = new List<Participant>();
	private List<Obstacle> obstacles = new List<Obstacle>();
	private int currentTurn = 0;

	public override void _Ready()
	{
		Captain captain = new Captain();
		AddChild(captain);
		captain.Setup("Anna", 150);
		party.Add(captain);

		Presenter presenter = new Presenter();
		AddChild(presenter);
		presenter.Setup("Jānis", 80);
		party.Add(presenter);

		TimeKeeper timeKeeper = new TimeKeeper();
		AddChild(timeKeeper);
		timeKeeper.Setup("Ieva", 100);
		party.Add(timeKeeper);

		obstacles.Add(GetNode<Obstacle>("PrinterQueue"));
		obstacles.Add(GetNode<Obstacle>("WifiDrop"));
		obstacles.Add(GetNode<Obstacle>("MissingMarker"));

		foreach (Participant p in party)
		{
			p.Finished += OnParticipantFinished;
			GD.Print(p.ParticipantName, ": sākumā ", p.GetEnergy());
		}

		foreach (Obstacle obstacle in obstacles)
		{
			GD.Print(obstacle.ObstacleName, ": sods ", obstacle.Penalty);
		}

		RunTournament();
	}

	private List<Participant> GetActiveParticipants()
	{
		List<Participant> active = new List<Participant>();

		foreach (Participant p in party)
		{
			if (p.IsActive())
				active.Add(p);
		}

		return active;
	}

	private void PlayTurn()
	{
		List<Participant> active = GetActiveParticipants();

		if (active.Count < 2 || obstacles.Count == 0)
			return;

		int participantIndex =
			(int)GD.RandRange(0, active.Count - 1);

		int obstacleIndex =
			(int)GD.RandRange(0, obstacles.Count - 1);

		Participant target = active[participantIndex];
		Obstacle obstacle = obstacles[obstacleIndex];

		currentTurn++;

		int before = target.GetEnergy();

		GD.Print("Kārta ", currentTurn, ": ",
			obstacle.ObstacleName, " -> ",
			target.ParticipantName);

		target.ApplyPenalty(obstacle.Penalty);

		GD.Print("Enerģija: ", before, " -> ",
			target.GetEnergy());
	}

	private void RunTournament()
	{
		if (obstacles.Count == 0 ||
			GetActiveParticipants().Count < 2)
		{
			GD.Print("Vajag vismaz divus aktīvus dalībniekus un vienu šķērsli.");
			return;
		}

		while (GetActiveParticipants().Count > 1 &&
			   currentTurn < 1000)
		{
			PlayTurn();
		}

		List<Participant> active = GetActiveParticipants();

		if (active.Count == 1)
		{
			GD.Print("Uzvarētājs: ",
				active[0].ParticipantName,
				"; kārtas: ", currentTurn);
		}
		else
		{
			GD.Print("Turnīrs apturēts. Pārbaudi enerģijas samazināšanu.");
		}
	}

	private void OnParticipantFinished(string participantName)
	{
		GD.Print(participantName, " izstājās");
	}
}
