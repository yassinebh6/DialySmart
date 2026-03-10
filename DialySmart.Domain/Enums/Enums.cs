using System;

namespace DialySmart.Domain.Enums
{
    public enum RoleUtilisateur
    {
        SuperAdmin,
        AdminCentre,
        Medecin,
        Infirmier,
        Technicien,
        Lecteur
    }

    public enum StatutPatient
    {
        Actif,
        Hospitalise,
        Transplante,
        Decede,
        Transfere,
        EnAttente
    }

    public enum Sexe
    {
        Masculin,
        Feminin
    }

    public enum TypeAccesVasculaire
    {
        FistuleArterioVeineuse,
        Prothese,
        CatheterTunnelise,
        CatheterNonTunnelise
    }

    public enum JourSemaine
    {
        Lundi,
        Mardi,
        Mercredi,
        Jeudi,
        Vendredi,
        Samedi,
        Dimanche
    }

    public enum MotifAbsence
    {
        Hospitalisation,
        Voyage,
        RefusPatient,
        DecesProche,
        RendezVousMedical,
        Autre
    }

    public enum StatutSeance
    {
        Planifiee,
        EnCours,
        Terminee,
        Annulee,
        ManqueeNonJustifiee,
        ManqueeJustifiee
    }

    public enum TypeAlerte
    {
        Hypotension,
        Hypertension,
        Tachycardie,
        Bradycardie,
        DebitInsuffisant,
        PressionElevee,
        ArretMachine
    }

    public enum SourceImport
    {
        SaisieManuelle,
        ImportLIS,
        ImportFichierCSV,
        ImportHL7
    }

    public enum NiveauAlerte
    {
        Info,
        Warning,
        Critique,
        Urgence
    }

    public enum TypeMedicament
    {
        EPO,
        FerIV,
        Heparine,
        Antihypertenseur,
        VitamineD,
        Phosphochelateur,
        Antibiotique,
        Autre
    }

    public enum FrequenceAdmin
    {
        AChaqueSéance,
        Hebdomadaire,
        Bimensuel,
        Mensuel,
        Ponctuel
    }

    public enum VoieAdministration
    {
        IntraveineuseDirect,
        IntraveineuseLente,
        SousCutanee,
        Orale,
        Sublinguale
    }

    public enum EtatGenerateur
    {
        Disponible,
        EnService,
        EnMaintenance,
        HorsService,
        ADessinfecter
    }

    public enum TypeMaintenance
    {
        Preventive,
        Curative,
        Desinfection,
        Calibration,
        Remplacement,
        Revision
    }

    public enum TypePrediction
    {
        RisqueHypotension,
        PredictionKtV,
        Mortalite6Mois,
        PoidsSecOptimal,
        AnomalieBiologique
    }

    public enum NiveauRisque
    {
        Faible,
        Modere,
        Eleve,
        Critique
    }

    public enum TypeNotification
    {
        SeanceManquee,
        AlerteBiologique,
        AlerteML,
        MaintenanceGenerateur,
        PrescriptionExpirante,
        ResultatBilan
    }
}