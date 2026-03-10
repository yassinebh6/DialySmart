using System;


public class PatientIntrouvableException : Exception
{
    public PatientIntrouvableException()
        : base("Patient introuvable")
    {
    }
}

