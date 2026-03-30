using Microsoft.Extensions.DependencyInjection;
using Sifc.AccountSvc.Domain.RoleAggregate;
using Sifc.AccountSvc.Domain.PaysAggregate;
using Sifc.AccountSvc.Domain.CommuneAggregate;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Sifc.AccountSvc.Infrastructure.Data;
public class AccountContextSeed
{
    public static async Task InitializeAsync(IServiceProvider serviceProvider)
    {
        using var appDbContext = serviceProvider.GetRequiredService<ApplicationDbContext>();
        if (appDbContext == null) return;

        var roleRepository = serviceProvider.GetRequiredService<IRoleRepository>();

        appDbContext.Database.EnsureCreated();




        if (!await appDbContext.Set<Role>().AnyAsync())
        {

            var roles = new List<(Guid Id, string Intitule, string[] Groupe, string Code, string CodeTypeActeur, Portee Portee, string Workflow, TypedActeur TypeActeur, string[] Permissions)>
{
    // Admin global procasef - Accès complet à tout le système
    (Guid.Parse("277350d1-4913-4941-8ca2-0fe59fd16e99"), "Admin global procasef", [], "ROLE_ADMIN", "role_admin", Portee.Globale, "informé", TypedActeur.Procasef,
        [
            "administration.systeme.full"
        ]),

    // Demandeur - Accès portail public
    (Guid.Parse("f0c6b1d3-4a5e-4c8b-9f7d-8c1e2f3a4b5c"), "Demandeur", [], "ROLE_DEMANDEUR", "role_demandeur", Portee.Globale, "informé", TypedActeur.Public,
        [
        "admin.dashboard.view",
            "commune.dashboard.view",
            "foncier.dashboard.view",
            "commune.procedures.view",
            "commune.cartographie.view",
            "commune.demande.create",
            "commune.demande.view",
            "commune.demande.details",
            "commune.demande.download",

            "commune.carte.view"
        ]),

    // Admin communal - Gestion complète de la commune
(Guid.Parse("a1b2c3d4-e5f6-78ab-9012-345678901234"), "Admin communal", [], "ROLE_ADMIN_COMMUNAL", "role_admin_communal", Portee.Locale, "informé", TypedActeur.Communal,
    [
        // Tableau de bord
        "admin.dashboard.view",
            "commune.dashboard.view",
            "foncier.dashboard.view",
        
        // Activités
        "commune.activites.view",
        "commune.activites.details",
        
        // Référentiel
        "commune.referentiel.view",
        "commune.referentiel.tarification.view",
        "commune.referentiel.tarification.edit",
        "commune.referentiel.signature.view",
        "commune.referentiel.signature.create",
        "commune.referentiel.signature.edit",
        "commune.referentiel.signature.delete",
        
        // Ma commune
        "commune.ma.commune.view",
        
        // Ma commune - Conseil Municipal
        "commune.conseil.view",
        "commune.conseil.create",
        "commune.conseil.details",
        "commune.conseil.edit",
        "commune.conseil.delete",
        "commune.conseil.members",
        "commune.conseil.member.add",
        "commune.conseil.member.delete",
        
        // Ma commune - CTASF
        "commune.ctasf.view",
        "commune.ctasf.create",
        "commune.ctasf.details",
        "commune.ctasf.edit",
        "commune.ctasf.delete",
        "commune.ctasf.members",
        "commune.ctasf.member.add",
        "commune.ctasf.member.delete",
        
        // Ma commune - Commission domaniale
        "commune.commission.view",
        "commune.commission.create",
        "commune.commission.details",
        "commune.commission.edit",
        "commune.commission.delete",
        "commune.commission.members",
        "commune.commission.member.add",
        "commune.commission.member.delete",
        
        // Ma commune - Membres
        "commune.membres.view",
        "commune.membres.create",
        "commune.membres.details",
        "commune.membres.edit",
        "commune.membres.delete",
        "commune.membres.document.view",
        "commune.membres.document.download",
        "commune.membres.activate",
        "commune.membres.deactivate",
        
        // Cartographie
        "commune.cartographie.view",
        
        // Cartographie - POAS
        "commune.poas.view",
        "commune.poas.create",
        "commune.poas.edit",
        "commune.poas.delete",
        "commune.poas.validate",
        "commune.poas.export.layers",
        "commune.poas.layers",
        "commune.poas.layers.import",
        
        // Cartographie - Carte
        "commune.carte.view",
        "commune.carte.layers.view",
        "commune.carte.zoom.in",
        "commune.carte.zoom.out",
        "commune.carte.view.extend",
        "commune.carte.view.previous",
        "commune.carte.view.next",
        "commune.carte.measure.distance",
        "commune.carte.measure.surface",
        "commune.carte.info",
        "commune.carte.draw.point",
        "commune.carte.draw.line",
        "commune.carte.draw.polygon",
        "commune.carte.delete",
        "commune.carte.split",
        "commune.carte.merge",
        "commune.carte.parcellaire.view",
        "commune.carte.parcellaire.display",
        "commune.carte.parcellaire.download.invalid",
        "commune.carte.search.view",
        "commune.carte.search.parcelle",
        
        // Procédures
        "commune.procedures.view",
        
        // Procédures - Demandes
        "commune.demande.view",
        "commune.demande.create",
        "commune.demande.search.demandeur",
        "commune.demande.details",
        "commune.demande.status",
        "commune.demande.status.select",
        "commune.demande.download",
        
        // Procédures - Ordre de mission
        "commune.mission.view",
        "commune.mission.create",
        "commune.mission.participant.ctasf.add",
        "commune.mission.participant.commission.add",
        "commune.mission.details",
        "commune.mission.print",
        "commune.mission.validate",
        
        // Procédures - Enquêtes
        "commune.enquetes.view",
        "commune.enquetes.pending.view",
        "commune.enquetes.pending.details",
        "commune.enquetes.pending.download",
        "commune.enquetes.done.view",
        "commune.enquetes.done.details",
        "commune.enquetes.submit.view",
        "commune.enquetes.submit.control",
        
        // Procédures - Contrôle
        "commune.controle.view",
        "commune.controle.reception.view",
        "commune.controle.reception.details",
        "commune.controle.reception.acknowledge",
        "commune.controle.topologique.view",
        "commune.controle.topologique.layers.view",
        "commune.controle.topologique.quality.view",
        "commune.controle.topologique.quality.zoom",
        "commune.controle.topologique.quality.send",
        "commune.controle.topologique.quality.download.report",
        "commune.controle.topologique.quality.download.invalid",
        "commune.controle.topologique.rejected.view",
        "commune.controle.qualite.view",
        "commune.controle.qualite.do",
        "commune.controle.qualite.details",
        "commune.controle.qualite.parcelle.view",
        "commune.controle.qualite.parcelle.arbitrer",
        "commune.controle.qualite.critere.statuer",
        "commune.controle.qualite.finalize",
        "commune.controle.qualite.rejected.view",
        "commune.controle.qualite.rejected.details",
        
        // Procédures - Planification
        "commune.planification.view",
        "commune.planification.lot.creer",
        "commune.planification.details",
        "commune.planification.reunion.commission",
        "commune.planification.reunion.ctasf",
        "commune.planification.reunion.municipal",
        "commune.planification.affichage",
        
        // Procédures - Réunions
        "commune.reunion.view",
        "commune.reunion.ctasf.view",
        "commune.reunion.ctasf.details",
        "commune.reunion.ctasf.decisions",
        "commune.reunion.ctasf.pv",
        "commune.reunion.commission.view",
        "commune.reunion.commission.details",
        "commune.reunion.commission.decisions",
        "commune.reunion.commission.pv",
        "commune.reunion.cadastre.view",
        "commune.reunion.cadastre.details",
        "commune.reunion.cadastre.shapefile.generate",
        "commune.reunion.cadastre.shapefile.import",
        "commune.reunion.cadastre.nicad.assign",
        "commune.reunion.municipal.view",
        "commune.reunion.municipal.details",
        "commune.reunion.municipal.decisions",
        "commune.reunion.municipal.pv",
        
        // Procédures - Cadastre
        "commune.cadastre.view",
        "commune.cadastre.shapefile",
        "commune.cadastre.nicad",
        "commune.cadastre.export",
        
        // Procédures - Affichage & Litiges
        "commune.affichage.deliberation.view",
        "commune.affichage.deliberation.details",
        "commune.affichage.deliberation.contest",

        "commune.affichage.details",
        "commune.litiges.view",
        "commune.litiges.details",
        
        // Procédures - Approbation État
        "commune.approbation.view",
        "commune.approbation.send.view",
        "commune.approbation.send.details",
        "commune.approbation.send.letter.generate",
        "commune.approbation.send.transmit",
        "commune.approbation.receive.view",
        "commune.approbation.receive.details",
        "commune.approbation.receive.mark",
        "commune.approbation.decision.view",
        "commune.approbation.decision.details",
        "commune.approbation.decision.etat",
        
        // Procédures - Droits fonciers
        "commune.droits.view",
        "commune.droits.frais.view",
        "commune.droits.frais.details",
        "commune.droits.frais.download",
        "commune.droits.frais.enregistrer",
        "commune.droits.validate.view",
        "commune.droits.validate.details",
        "commune.droits.validate.download",
        "commune.droits.validate.paiement",
        "commune.droits.assign.view",
        "commune.droits.assign.details",
        "commune.droits.assign.download",
        "commune.droits.assign.proceed",
        
        // Procédures - Installation
        "commune.installation.view",
        "commune.installation.planification.view",
        "commune.installation.planification.details",
        "commune.installation.planification.download",
        "commune.installation.planification.confirm",
        "commune.installation.effective.view",
        "commune.installation.effective.details",
        "commune.installation.effective.download",
        
        // Procédures - Demande clôturée
        "commune.demande.cloturee.view",
        "commune.demande.cloturee.download",
        
        // Proc. Systématiques - Ordres de mission
        "commune.syst.mission.view",
        "commune.syst.mission.details",
        "commune.syst.mission.receive",
        "commune.syst.mission.print",
        "commune.syst.mission.import.signed",
        "commune.syst.mission.validate",
        
        // Proc. Systématiques - Retour opérateur foncier
        "commune.syst.operateur.view",
        "commune.syst.operateur.create",
        "commune.syst.operateur.details",
        "commune.syst.operateur.publish",
        "commune.syst.operateur.finish",
        "commune.syst.operateur.delete",
        "commune.syst.operateur.avis.view",
        "commune.syst.operateur.avis.download",
        
        // Proc. Systématiques - Planification réunion
        "commune.syst.planification.view",
        "commune.syst.planification.lot.create",
        "commune.syst.planification.details",
        "commune.syst.planification.reunion.commission",
        "commune.syst.planification.reunion.ctasf",
        "commune.syst.planification.reunion.municipal",
        "commune.syst.planification.affichage",
        
        // Proc. Systématiques - Réunions
        "commune.syst.reunion.view",
        "commune.syst.reunion.ctasf.view",
        "commune.syst.reunion.ctasf.details",
        "commune.syst.reunion.ctasf.decisions",
        "commune.syst.reunion.ctasf.pv",
        "commune.syst.reunion.commission.view",
        "commune.syst.reunion.commission.details",
        "commune.syst.reunion.commission.decisions",
        "commune.syst.reunion.commission.pv",
        "commune.syst.reunion.municipal.view",
        "commune.syst.reunion.municipal.details",
        "commune.syst.reunion.municipal.decisions",
        "commune.syst.reunion.municipal.pv",
        
        // Proc. Systématiques - Affichage délibération
        "commune.syst.affichage.deliberation.view",
        "commune.syst.affichage.deliberation.planifier",
        "commune.syst.affichage.deliberation.details",
        "commune.syst.affichage.deliberation.terminer",
        "commune.syst.affichage.deliberation.pv",
        
        // Proc. Systématiques - Litiges
        "commune.syst.litiges.view",
        
        // Proc. Systématiques - Approbation État
        "commune.syst.approbation.view",
        "commune.syst.approbation.send.view",
        "commune.syst.approbation.send.details",
        "commune.syst.approbation.send.transmit",
        "commune.syst.approbation.receive.view",
        "commune.syst.approbation.receive.details",
        "commune.syst.approbation.receive.mark",
        "commune.syst.approbation.receive.letter.view",
        "commune.syst.approbation.receive.letter.download",
        "commune.syst.approbation.decision.view",
        "commune.syst.approbation.decision.details",
        "commune.syst.approbation.decision.etat",
        "commune.syst.approbation.decision.representant",
        "commune.syst.approbation.decision.pv",
        
        // Proc. Systématiques - Affichage
        "commune.syst.affichage.view",
        "commune.syst.affichage.details",
        
        // Proc. Systématiques - Droits fonciers
        "commune.syst.droits.view",
        "commune.syst.droits.frais.view",
        "commune.syst.droits.frais.details",
        "commune.syst.droits.frais.add",
        "commune.syst.droits.frais.validate",
        "commune.syst.droits.frais.receipt.preview",
        "commune.syst.droits.frais.receipt.download",
        "commune.syst.droits.assign.view",
        "commune.syst.droits.assign.create",
        "commune.syst.droits.assign.details",
        "commune.syst.droits.assign.edit",
        "commune.syst.droits.assign.dossier.details",
        "commune.syst.droits.assign.delete",
        
        // Proc. Systématiques - Installation
        "commune.syst.installation.view",
        "commune.syst.installation.planification.view",
        "commune.syst.installation.planification.create",
        "commune.syst.installation.planification.details",
        "commune.syst.installation.planification.edit",
        "commune.syst.installation.planification.dossier.details",
        "commune.syst.installation.planification.delete",
        "commune.syst.installation.effective.view",
        "commune.syst.installation.effective.details",
        
        // Proc. Désaffectation
        "commune.desaffectation.view",
        "commune.desaffectation.saisines.view",
        "commune.desaffectation.saisines.create",
        "commune.desaffectation.saisines.draft",
        "commune.desaffectation.saisines.submit",
        "commune.desaffectation.saisines.details",
        "commune.desaffectation.saisines.receipt.download",
        "commune.desaffectation.saisines.validate",
        "commune.desaffectation.saisines.delete",
        
        // Reprise de données
        "commune.reprise.view",
        "commune.reprise.import",
        
        // Registres
        "commune.registre.view",
        
        // Registres - Dépôt de demande
        "commune.registre.depot.view",
        
        // Registres - Registre foncier
        "commune.registre.foncier.view",
        
        // Projet & Opération - Opérateurs fonciers
        "commune.operateurs.view",
        "commune.operateurs.details",
        "commune.operateurs.edit",
        "commune.operateurs.delete",
        "commune.operateurs.create.member",
        "commune.operateurs.toggle",
        "commune.operateurs.member.document.add",
        "commune.operateurs.member.document.download",
        
        // Projet & Opération - Grappes
        "commune.grappes.view",
        "commune.grappes.create",
        "commune.grappes.refresh",
        "commune.grappes.edit",
        "commune.grappes.details",
        "commune.grappes.delete",
        "commune.grappes.affecter",
        
        // Projet & Opération - Liste des projets
        "commune.projets.view",
        "commune.projets.create",
        "commune.projets.details",
        "commune.projets.edit",
        "commune.projets.delete",
        
        // Projet & Opération - Livrables
        "commune.livrables.view",
        "commune.livrables.validate",
        "commune.livrables.reject",
        "commune.livrables.observe",
        "commune.livrables.create",
        
        // Audit Parcellaire
        "commune.audit.view",
        
        // Audit Parcellaire - Capture snapshot
        "commune.audit.capture.view",
        
        // Audit Parcellaire - Gestion snapshots
        "commune.audit.gestion.view",
        
        // Réclamations
        "commune.reclamations.view",
        "commune.reclamations.dashboard.view",
        "commune.reclamations.create",
        "commune.reclamations.list.view",
        "commune.reclamations.params.view",
        "commune.reclamations.params.comite",
        "commune.reclamations.reprise.view",
        "commune.reclamations.reprise.import",
        
        // GED
        "commune.ged.view",
        
        // BI
        "commune.bi.view",
        "commune.bi.dashboard.view",
        "commune.bi.rapports.view",
        "commune.bi.rapports.publish",
        "commune.bi.rapports.save",
        "commune.bi.rapports.archive",
        "commune.bi.suivi.view",
        
        // Gestion délais
        "commune.delais.view",
        "commune.delais.dashboard.refresh",
        "commune.delais.procedures.view",
        "commune.delais.rapports.view",
        "commune.delais.params.view",
        "commune.delais.params.template.create",
        "commune.delais.params.template.edit",
        "commune.delais.params.template.delete"
    ]),    // Administrateur opérateur foncier
    (Guid.Parse("12345678-1234-1234-1234-123456789012"), "Administrateur opérateur foncier", [], "ROLE_ADMIN_OPERATEUR", "role_admin_operateur", Portee.Globale, "informé", TypedActeur.OperateurFoncier,
        [
            // Tableau de bord
            "admin.dashboard.view",
            "commune.dashboard.view",
            "foncier.dashboard.view",

            // Activités
            "foncier.activites.view",
            "foncier.activites.details",
            
            // Administration
            "foncier.admin.view",
            "foncier.admin.info",
            "foncier.admin.membres.view",
            "foncier.admin.membres.create",
            "foncier.admin.membres.edit",
            "foncier.admin.membres.document.add",
            "foncier.admin.membres.document.download",
            
            // Projets en cours
            "foncier.projets.view",
            "foncier.projets.details",
            "foncier.projets.livrable.view",
            
            // Livrables
            "foncier.livrables.view",
            
            // Livrables - Soumission
            "foncier.livrables.soumission.view",
            "foncier.livrables.soumission.details",
            "foncier.livrables.soumission.file.add",
            "foncier.livrables.soumission.file.upload",
            "foncier.livrables.soumission.submit",
            
            // Livrables - Validation
            "foncier.livrables.validation.view",
            "foncier.livrables.validation.details",
            "foncier.livrables.validation.receive",
            "foncier.livrables.validation.file.view",
            "foncier.livrables.validation.file.download",
            "foncier.livrables.validation.decide",
            "foncier.livrables.validation.pv.view",
            "foncier.livrables.validation.pv.download",
            
            // Mission planification
            "foncier.planification.view",
            "foncier.planification.zone.add",
            "foncier.planification.layer.import",
            
            // Ordre de mission
            "foncier.mission.view",
            "foncier.mission.details",
            "foncier.mission.transmit",
            
            // Gestion des enquêtes
            "foncier.enquetes.view",
            
            // Enquêtes - Mes missions
            "foncier.enquetes.missions.view",
            "foncier.enquetes.missions.details",
            "foncier.enquetes.missions.start",
            "foncier.enquetes.missions.finish",
            
            // Enquêtes - Mes dossiers
            "foncier.enquetes.dossiers.view",
            "foncier.enquetes.dossiers.lot.add",
            "foncier.enquetes.dossiers.details",
            "foncier.enquetes.dossiers.delete",
            
            // Enquêtes - Gestion lots
            "foncier.enquetes.lots.view",
            "foncier.enquetes.lots.create",
            "foncier.enquetes.lots.details",
            "foncier.enquetes.lots.submit",
            
            // Contrôle topologique
            "foncier.ct.view",
            "foncier.ct.reception.view",
            "foncier.ct.reception.details",
            "foncier.ct.reception.acknowledge",
            "foncier.ct.control.view",
            "foncier.ct.control.layers.view",
            "foncier.ct.control.quality.view",
            "foncier.ct.control.quality.send",
            "foncier.ct.control.quality.import.zip",
            "foncier.ct.control.quality.parcelles.points",
            "foncier.ct.control.quality.import.geojson",
            "foncier.ct.control.quality.edit",
            "foncier.ct.control.operations.view",
            "foncier.ct.control.operations.split",
            
            // Contrôle qualité
            "foncier.cq.view",
            
            // Contrôle qualité - Opérateur
            "foncier.cq.operateur.view",
            "foncier.cq.operateur.details",
            "foncier.cq.operateur.receive",
            "foncier.cq.operateur.control",
            "foncier.cq.operateur.parcel.view",
            "foncier.cq.operateur.parcel.arbitrer",
            
            // Contrôle qualité - URM
            "foncier.cq.urm.view",
            "foncier.cq.urm.details",
            "foncier.cq.urm.receive",
            "foncier.cq.urm.control",
            "foncier.cq.urm.parcel.view",
            "foncier.cq.urm.parcel.arbitrer",
            
            // Contrôle qualité - NICAD
            "foncier.cq.nicad.view",
            "foncier.cq.nicad.details",
            "foncier.cq.nicad.receive",
            "foncier.cq.nicad.decide",
            "foncier.cq.nicad.edit"
        ]),

    // Enqueteur foncier opérateur
    (Guid.Parse("abcdefab-cdef-abcd-efab-cdefabcdefab"), "Enqueteur foncier opérateur", [], "ROLE_ENQUETEUR_OPERATEUR", "role_enqueteur_operateur", Portee.Globale, "informé", TypedActeur.OperateurFoncier,
        [
        "admin.dashboard.view",
            "commune.dashboard.view",
            "foncier.dashboard.view",
            "commune.procedures.view",
            "commune.cartographie.view",
            "commune.enquetes.view",
            "commune.enquetes.details",
            "commune.enquetes.download",
            "commune.enquetes.submit",
            "commune.controle.topologique",
            "commune.syst.mission",
            "commune.carte.view",
            "commune.ged.view"
        ]),

    // Enqueteur foncier communal
    (Guid.Parse("11111111-2222-3333-4444-555555555555"), "Enqueteur foncier communal", [], "ROLE_ENQUETEUR_FONCIER_COMMUNAL", "role_enqueteur_foncier_communal", Portee.Globale, "informé", TypedActeur.Communal,
        [
            "admin.dashboard.view",
            "commune.dashboard.view",
            "foncier.dashboard.view",

            // Procédures
            "commune.procedures.view",
            
            // Demandes
            "commune.demande.view",
            "commune.demande.create",
            "commune.demande.details",
            "commune.demande.status",
            "commune.demande.download",
            
            // Ordre de mission
            "commune.mission.view",
            
            // Enquêtes
            "commune.enquetes.view",
            "commune.enquetes.details",
            "commune.enquetes.download",
            "commune.enquetes.submit",
            
            // Contrôle
            "commune.controle.view",
            "commune.controle.reception",
            
            // Droits
            "commune.droits.view",
            "commune.droits.assign",
            
            // Cartographie
            "commune.cartographie.view",
            "commune.carte.view",
            "commune.carte.layers",
            "commune.poas.view",
            
            // GED
            "commune.ged.view",
            
            // Délais
            "commune.delais.view",
            "commune.delais.dashboard.refresh",
            "commune.delais.procedures.view",
            
            // Registres
            "commune.registre.view",
            "commune.registre.depot.view",
            "commune.registre.foncier.view"
        ]),

    // Membre de la commission domaniale
    (Guid.Parse("22222222-3333-4444-5555-666666666666"), "Membre de la commission domaniale", [], "ROLE_MEMBRE_COMMISSION_DOMANIALE", "role_membre_commission_domaniale", Portee.Globale, "Validation", TypedActeur.Communal,
        [
            "admin.dashboard.view",
            "commune.dashboard.view",
            "foncier.dashboard.view",
            // Procédures
            "commune.procedures.view",
            
            // Demandes
            "commune.demande.view",
            "commune.demande.details",
            "commune.demande.download",
            
            // Enquêtes
            "commune.enquetes.view",
            
            // Réunions
            "commune.reunion.view",
            "commune.reunion.details",
            "commune.reunion.decisions",
            "commune.reunion.pv",
            
            // Affichage
            
            
            // Cartographie
            "commune.cartographie.view",
            "commune.carte.view",
            
            // GED
            "commune.ged.view",
            
            // Réclamations
            "commune.reclamations.view",
            "commune.reclamations.list.view",
            "commune.reclamations.create"
        ]),

    // Membre du CTASF
    (Guid.Parse("33333333-4444-5555-6666-777777777777"), "Membre du CTASF", [], "ROLE_MEMBRE_CTASF", "role_membre_ctasf", Portee.Globale, "approbation", TypedActeur.Communal,
        [
            "admin.dashboard.view",
            "commune.dashboard.view",
            "foncier.dashboard.view",
            // Procédures
            "commune.procedures.view",
            
            // Demandes
            "commune.demande.view",
            "commune.demande.details",
            "commune.demande.download",
            
            // Contrôle qualité
            "commune.controle.view",
            "commune.controle.qualite",
            
            // Réunions
            "commune.reunion.view",
            "commune.reunion.details",
            "commune.reunion.decisions",
            "commune.reunion.pv",
            
            // Cartographie
            "commune.cartographie.view",
            "commune.carte.view",
            
            // GED
            "commune.ged.view"
        ]),

    // Membre du conseil municipal
    (Guid.Parse("44444444-5555-6666-7777-888888888888"), "Membre du conseil municipal", [], "ROLE_MEMBRE_CONSEIL_MUNICIPAL", "role_membre_conseil_municipal", Portee.Globale, "Validation", TypedActeur.Communal,
        [
            "admin.dashboard.view",
            "commune.dashboard.view",
            "foncier.dashboard.view",

            // Procédures
            "commune.procedures.view",
            
            // Demandes
            "commune.demande.view",
            "commune.demande.details",
            "commune.demande.download",
            
            // Réunions
            "commune.reunion.view",
            "commune.reunion.details",
            "commune.reunion.decisions",
            "commune.reunion.pv",
            
            // Affichage
            
            
            // Désaffectation
            "commune.desaffectation.view",
            
            // GED
            "commune.ged.view",
            
            // Délais
            "commune.delais.view",
            "commune.delais.dashboard.refresh"
        ]),

    // Agent communal
    (Guid.Parse("55555555-6666-7777-8888-999999999999"), "Agent communal", [], "ROLE_AGENT_COMMUNAL", "role_agent_communal", Portee.Globale, "informé", TypedActeur.Communal,
        [
            "admin.dashboard.view",
            "commune.dashboard.view",
            "foncier.dashboard.view",
            // Procédures
            "commune.procedures.view",
            
            // Demandes
            "commune.demande.view",
            "commune.demande.create",
            "commune.demande.details",
            "commune.demande.download",
            
            // Cartographie
            "commune.cartographie.view",
            "commune.carte.view",
            
            // GED
            "commune.ged.view"
        ]),

    // Sous-préfet
    (Guid.Parse("66666666-7777-8888-9999-aaaaaaaaaaaa"), "Sous-préfet", [], "ROLE_SOUS_PREFET", "role_sous_prefet", Portee.Globale, "Validation", TypedActeur.Arrondissement,
        [
            "admin.dashboard.view",
            "commune.dashboard.view",
            "foncier.dashboard.view",
            // Procédures
            "commune.procedures.view",
            
            // Demandes
            "commune.demande.view",
            "commune.demande.details",
            "commune.demande.download",
            
            // Approbation
            "commune.approbation.view",
            "commune.approbation.receive",
            "commune.approbation.decision",
            
            // Affichage
            
            
            // GED
            "commune.ged.view",
            
            // Délais
            "commune.delais.view",
            "commune.delais.dashboard.refresh",
            "commune.delais.procedures.view"
        ]),

    // Préfet
    (Guid.Parse("66666666-7777-8888-9999-bbbbbbbbbbbb"), "Préfet", [], "ROLE_PREFET", "role_prefet", Portee.Globale, "Validation", TypedActeur.Departement,
        [
            "admin.dashboard.view",
            "commune.dashboard.view",
            "foncier.dashboard.view",
            
            // Procédures
            "commune.procedures.view",
            
            // Demandes
            "commune.demande.view",
            "commune.demande.details",
            "commune.demande.download",
            
            // Approbation
            "commune.approbation.view",
            "commune.approbation.receive",
            "commune.approbation.decision",
            
            // Affichage
            
            
            // GED
            "commune.ged.view",
            
            // Délais
            "commune.delais.view",
            "commune.delais.dashboard.refresh",
            "commune.delais.procedures.view"
        ]),

    // Gouverneur
    (Guid.Parse("66666666-7777-8888-9999-cccccccccccc"), "Gouverneur", [], "ROLE_GOUVERNEUR", "role_gouverneur", Portee.Globale, "Validation", TypedActeur.Region,
        [
            "admin.dashboard.view",
            "commune.dashboard.view",
            "foncier.dashboard.view",
            
            // Procédures
            "commune.procedures.view",
            
            // Demandes
            "commune.demande.view",
            "commune.demande.details",
            "commune.demande.download",
            
            // Approbation
            "commune.approbation.view",
            "commune.approbation.receive",
            "commune.approbation.decision",
            
            // Affichage
            
            
            // GED
            "commune.ged.view",
            
            // Délais
            "commune.delais.view",
            "commune.delais.dashboard.refresh",
            "commune.delais.procedures.view"
        ]),

    // Cadastre
    (Guid.Parse("77777777-8888-9999-aaaa-bbbbbbbbbbbb"), "Cadastre", [], "ROLE_CADASTRE", "role_cadastre", Portee.Globale, "informé", TypedActeur.National,
        [
            "admin.dashboard.view",
            "commune.dashboard.view",
            "foncier.dashboard.view",
            
            // Procédures
            "commune.procedures.view",
            
            // Demandes
            "commune.demande.view",
            "commune.demande.details",
            
            // Contrôle
            "commune.controle.view",
            "commune.controle.topologique",
            
            // Cadastre
            "commune.cadastre.view",
            "commune.cadastre.shapefile",
            "commune.cadastre.nicad",
            "commune.cadastre.export",
            
            // Planification (NICAD)
            "commune.planification.view",
            
            // Cartographie
            "commune.cartographie.view",
            "commune.carte.view",
            "commune.carte.layers",
            "commune.poas.view",
            
            // GED
            "commune.ged.view",
            
            // Registres
            "commune.registre.view",
            "commune.registre.foncier.view"
        ]),

    // Chef de village
    (Guid.Parse("88888888-9999-aaaa-bbbb-cccccccccccc"), "Chef de village", [], "ROLE_CHEF_VILLAGE", "role_chef_village", Portee.Globale, "informé", TypedActeur.Local,
        [
            // Procédures
            "admin.dashboard.view",
            "commune.dashboard.view",
            "foncier.dashboard.view",
            
            // Demandes
            "commune.demande.view",
            "commune.demande.details",
            
            // Enquêtes
            "commune.enquetes.view",
            
            // Réunions
            "commune.reunion.view",
            
            // Affichage
            
            
            // Cartographie
            "commune.cartographie.view",
            "commune.carte.view"
        ]),

    // Controleur qualité opérateur foncier
    (Guid.Parse("99999999-aaaa-bbbb-cccc-dddddddddddd"), "Controleur qualité opérateur foncier", [], "ROLE_CONTROLEUR_QUALITE_OPERATEUR", "role_controleur_qualite_operateur", Portee.Globale, "Validation", TypedActeur.OperateurFoncier,
        [
            "admin.dashboard.view",
            "commune.dashboard.view",
            "foncier.dashboard.view",

            // Procédures
            "commune.procedures.view",
            
            // Demandes
            "commune.demande.view",
            "commune.demande.details",
            
            // Contrôle
            "commune.controle.view",
            "commune.controle.qualite",
            "commune.controle.topologique",
            "commune.controle.finalize",
            "commune.controle.export",
            
            // Enquêtes
            "commune.enquetes.view",
            "commune.enquetes.submit",
            
            // Cartographie
            "commune.cartographie.view",
            "commune.carte.view",
            
            // GED
            "commune.ged.view"
        ]),

    // Controleur qualité Procasef (URM)
    (Guid.Parse("aaaaaaaa-bbbb-cccc-dddd-eeeeeeeeeeee"), "Controleur qualité Procasef (URM)", [], "ROLE_RESPONSABLEURM", "role_responsableurm", Portee.Globale, "Validation", TypedActeur.Procasef,
        [
            "admin.dashboard.view",
            "commune.dashboard.view",
            "foncier.dashboard.view",
            "admin.projets.operations.view",

            "admin.urm.view",
            "admin.urm.details",
            "admin.urm.accuser.reception",
            "admin.urm.controle.manuel"
        ]),

    // Controleur qualité commune
    (Guid.Parse("cccccccc-dddd-eeee-ffff-111111111111"), "Controleur qualité commune", [], "ROLE_CONTROLEUR_QUALITE_COMMUNE", "role_controleur_qualite_commune", Portee.Globale, "Validation", TypedActeur.Communal,
        [
            "admin.dashboard.view",
            "commune.dashboard.view",
            "foncier.dashboard.view",
            
            // Procédures
            "commune.procedures.view",
            
            // Demandes
            "commune.demande.view",
            "commune.demande.details",
            
            // Contrôle
            "commune.controle.view",
            "commune.controle.qualite",
            "commune.controle.reception",
            "commune.controle.finalize",
            "commune.controle.export",
            
            // Cartographie
            "commune.cartographie.view",
            "commune.carte.view",
            
            // GED
            "commune.ged.view"
        ]),

    // Le maire
    (Guid.Parse("dddddddd-eeee-ffff-1111-222222222222"), "Le maire", [], "ROLE_MAIRE", "role_maire", Portee.Globale, "informé", TypedActeur.Communal,
        [
            "admin.dashboard.view",
            "commune.dashboard.view",
            "foncier.dashboard.view",

            // Procédures
            "commune.procedures.view",
            
            // Demandes
            "commune.demande.view",
            "commune.demande.details",
            "commune.demande.status",
            "commune.demande.download",
            
            // Réunions
            "commune.reunion.view",
            "commune.reunion.details",
            "commune.reunion.decisions",
            "commune.reunion.pv",
            
            // Approbation
            "commune.approbation.view",
            "commune.approbation.letter",
            "commune.approbation.transmit",
            
            // Affichage
            
            
            // Installation
            "commune.installation.view",
            "commune.installation.confirm",
            
            // Désaffectation
            "commune.desaffectation.view",
            
            // GED
            "commune.ged.view",
            
            // Délais
            "commune.delais.view",
            "commune.delais.dashboard.refresh",
            "commune.delais.procedures.view",
            
            // Référentiel
            "commune.referentiel.view",
            "commune.referentiel.signature.view",
            
            // Ma commune
            "commune.ma.commune.view",
            "commune.conseil.view",
            "commune.ctasf.view",
            "commune.commission.view"
        ]),

    // Gestionnaire des plaintes
    (Guid.Parse("eeeeeeee-ffff-1111-2222-333333333333"), "Gestionnaire des plaintes", [], "ROLE_GESTIONNAIRE_PLAINTES", "role_gestionnaire_plaintes", Portee.Globale, "blocage dossier", TypedActeur.National,
        [
            "admin.dashboard.view",
            "commune.dashboard.view",
            "foncier.dashboard.view",
            
            // Procédures
            "commune.procedures.view",
            
            // Réclamations
            "commune.reclamations.view",
            "commune.reclamations.dashboard.view",
            "commune.reclamations.list.view",
            "commune.reclamations.create",
            "commune.reclamations.params.view",
            "commune.reclamations.params.comite",
            
            // Demandes
            "commune.demande.view",
            "commune.demande.details",
            
            // Litiges
            "commune.litiges.view",
            "commune.litiges.export",
            
            // GED
            "commune.ged.view"
        ]),

    // Admin BI
    (Guid.Parse("ffffffff-1111-2222-3333-444444444444"), "Admin BI", [], "ROLE_ADMIN_BI", "role_admin_bi", Portee.Globale, "informé", TypedActeur.Procasef,
        [
            "admin.dashboard.view",
            "commune.dashboard.view",
            "foncier.dashboard.view",
            
            // BI
            "commune.bi.view",
            "commune.bi.rapports.view",
            "commune.bi.rapports.publish",
            "commune.bi.rapports.save",
            "commune.bi.rapports.archive",
            "commune.bi.suivi.view",
            "commune.bi.dashboard.view",
            
            // Délais
            "commune.delais.view",
            "commune.delais.dashboard.refresh",
            "commune.delais.procedures.view",
            "commune.delais.rapports.view",
            "commune.delais.params.view",
            "commune.delais.params.template.create",
            "commune.delais.params.template.edit",
            "commune.delais.params.template.delete",
            
            // Activités
            "commune.activites.view",
            "commune.activites.details"
        ]),

    // Secrétaire Communal
    (Guid.Parse("ffffffff-3333-2222-3333-444444444444"), "Secrétaire Communal", [], "ROLE_SECRETAIRE_COMMUNAL", "role_secretaire_communal", Portee.Globale, "informé", TypedActeur.Communal,
        [
            "admin.dashboard.view",
            "commune.dashboard.view",
            "foncier.dashboard.view",
            
            // Procédures
            "commune.procedures.view",
            
            // Demandes
            "commune.demande.view",
            "commune.demande.create",
            "commune.demande.details",
            "commune.demande.download",
            
            // Réunions
            "commune.reunion.view",
            "commune.reunion.details",
            "commune.reunion.pv",
            
            // Affichage
            
            
            // GED
            "commune.ged.view",
            
            // Registres
            "commune.registre.view",
            "commune.registre.depot.view",
            "commune.registre.foncier.view"
        ]),
};

            foreach (var (id, intitule, groupe, code, codeTypeActeur, portee, workflow, typeActeur, permissions) in roles)
            {
                var role = Role.Create(
                    RoleId.FromValue(id),
                    intitule,
                    groupe,
                    code,
                    codeTypeActeur,
                    portee,
                    workflow,
                    typeActeur,
                    permissions,
                    roleRepository,
                    isSystemGenerated: true
                );
                appDbContext.Set<Role>().Add(role);
            }

            await appDbContext.SaveChangesAsync();
        }
        // Seed Pays data
        if (!await appDbContext.Set<Pays>().AnyAsync())
        {
            var paysJsonPath = GetSeedsFilePath("pays.json");

            if (File.Exists(paysJsonPath))
            {
                var paysJson = await File.ReadAllTextAsync(paysJsonPath);
                var paysData = JsonSerializer.Deserialize<PaysData[]>(paysJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (paysData != null)
                {
                    foreach (var paysItem in paysData)
                    {
                        var pays = Pays.CreateNew(
                            PaysId.FromValue(Guid.Parse(paysItem.Id)),
                            paysItem.Libelle,
                            paysItem.Code,
                            paysItem.Nationalite
                        );
                        appDbContext.Set<Pays>().Add(pays);
                    }
                    await appDbContext.SaveChangesAsync();
                }
            }
        }

        // Seed Communes data
        if (!await appDbContext.Set<Commune>().AnyAsync())
        {
            var communesJsonPath = GetSeedsFilePath("communes.json");

            if (File.Exists(communesJsonPath))
            {
                var communesJson = await File.ReadAllTextAsync(communesJsonPath);
                var communesData = JsonSerializer.Deserialize<CommuneData[]>(communesJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (communesData != null)
                {
                    foreach (var communeItem in communesData)
                    {
                        var commune = Commune.CreateNew(
                            CommuneId.FromValue(Guid.Parse(communeItem.Id)),
                            communeItem.Name
                        );
                        appDbContext.Set<Commune>().Add(commune);
                    }
                    await appDbContext.SaveChangesAsync();
                }
            }
        }
    }

    private static string GetSeedsFilePath(string fileName)
    {
        var assemblyDirectory = Path.GetDirectoryName(typeof(AccountContextSeed).Assembly.Location);
        var currentDirectory = assemblyDirectory;

        // Search for Seeds folder by traversing up the directory tree
        while (currentDirectory != null && !string.IsNullOrEmpty(currentDirectory))
        {
            var seedsPath = Path.Combine(currentDirectory, "Seeds", fileName);
            if (File.Exists(seedsPath))
            {
                return seedsPath;
            }

            // Move to parent directory
            var parentDirectory = Directory.GetParent(currentDirectory);
            if (parentDirectory == null) break;

            // Look for Infrastructure project in sibling directories
            var infrastructureDirectories = parentDirectory.GetDirectories()
                .Where(d => d.Name.Contains("Infrastructure", StringComparison.OrdinalIgnoreCase));

            foreach (var infraDir in infrastructureDirectories)
            {
                var infraSeedsPath = Path.Combine(infraDir.FullName, "Seeds", fileName);
                if (File.Exists(infraSeedsPath))
                {
                    return infraSeedsPath;
                }
            }

            currentDirectory = parentDirectory.FullName;
        }

        // Fallback to common relative paths
        var fallbackPaths = new[]
        {
            Path.Combine(Directory.GetCurrentDirectory(), "Seeds", fileName),
            Path.Combine(assemblyDirectory ?? string.Empty, "Seeds", fileName)
        };

        return fallbackPaths.FirstOrDefault(File.Exists) ??
               Path.Combine(Directory.GetCurrentDirectory(), "Seeds", fileName);
    }

    private class PaysData
    {
        [JsonPropertyName("id")]
        public string Id { get; set; } = string.Empty;

        [JsonPropertyName("libelle")]
        public string Libelle { get; set; } = string.Empty;

        [JsonPropertyName("code")]
        public string Code { get; set; } = string.Empty;

        [JsonPropertyName("nationalite")]
        public string Nationalite { get; set; } = string.Empty;
    }

    private class CommuneData
    {
        [JsonPropertyName("id")]
        public string Id { get; set; } = string.Empty;

        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("codeCommune")]
        public string CodeCommune { get; set; } = string.Empty;

        [JsonPropertyName("codeArrondissement")]
        public string CodeArrondissement { get; set; } = string.Empty;

        [JsonPropertyName("arrondissementId")]
        public string ArrondissementId { get; set; } = string.Empty;
    }
}
