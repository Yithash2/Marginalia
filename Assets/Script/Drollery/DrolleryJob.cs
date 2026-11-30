using System.Collections.Generic;

[System.Serializable]
public struct DrolleryJob
{
    public enum JobType
    {
        None, Glaneuse, Encreuse, Broyeuse, Enlumineuse
    }

    public static Dictionary<JobType, DrolleryJob> Jobs = new Dictionary<JobType, DrolleryJob>
    {
        { JobType.Glaneuse, new DrolleryJob(5,JobType.Glaneuse,new(1,0,0))},
        { JobType.Encreuse, new DrolleryJob(5,JobType.Encreuse,new(0,1,0))},
        { JobType.Broyeuse, new DrolleryJob(6,JobType.Broyeuse,new(0,0,1))},
        { JobType.None, new DrolleryJob(0, JobType.None, new Gain(0,0,0))},
        { JobType.Enlumineuse , new DrolleryJob(0, JobType.Enlumineuse, new Gain(0,0,0))}
    };

    public JobType type;

    public float cycle;

    [System.Serializable]
    public struct Gain
    {
        public int Letter;
        public int Ink;
        public int Pigment;

        public Gain(int letter, int ink, int pigment)
        {
            Letter = letter;
            Ink = ink;
            Pigment = pigment;
        }
    }
    public Gain GainPerCycle;

    public DrolleryJob(float cycle, JobType type, Gain gainPerCycle)
    {
        this.cycle = cycle;
        this.type = type;
        GainPerCycle = gainPerCycle;
    }
}
