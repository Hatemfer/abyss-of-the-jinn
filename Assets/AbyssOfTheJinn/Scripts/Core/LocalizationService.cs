using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace AbyssOfTheJinn.Core
{
    public static class LocalizationService
    {
        private static readonly Dictionary<string, (string en, string fr)> Table =
            new Dictionary<string, (string en, string fr)>
        {
            ["game_title"] = ("ABYSS OF THE JINN", "LES PROFONDEURS DU DJINN"),
            ["game_subtitle"] = ("Dive for Sunken Treasure  •  Outwit the Sea Jinn's 3 Riddles", "Plongez vers le Trésor  •  Déjouez les 3 Énigmes du Djinn"),
            ["controls_tip"] = ("Swim: WASD / Arrow Keys  |  Collect Gold & Air Bubbles  |  Reach the Chest to summon the Jinn!", "Nager : WASD / Flèches  |  Collectez Or & Bulles d'Air  |  Rejoignez le Coffre pour invoquer le Djinn !"),
            ["btn_play"] = ("START DIVE", "PLONGER"),
            ["btn_levels"] = ("SELECT DEPTH", "CHOISIR LA PROFONDEUR"),
            ["btn_story"] = ("STORY", "HISTOIRE"),
            ["btn_prefs"] = ("PREFERENCES", "PRÉFÉRENCES"),
            ["story_title"] = ("THE LEGEND OF THE SEA JINN", "LA LÉGENDE DU DJINN DES MERS"),
            ["story_body"] = (
                "Centuries ago, a cursed galleon sank with a treasure guarded by the Sea Jinn — an ancient spirit who rewards only those with both COURAGE and WISDOM.\n\n" +
                "Descend through 3 ocean depths (-30m, -180m, -500m). Your flashlight awakens the giant Abyssal Leviathan hunting you from behind while your Oxygen drains.\n\n" +
                "Survive the chase, reach each Sunken Chest, and answer at least 2 of the Sea Jinn's 3 riddles to claim the treasure!",
                "Il y a des siècles, un navire légendaire a coulé avec un trésor gardé par le Djinn des Mers — un esprit ancien qui ne récompense que le COURAGE et la SAGESSE.\n\n" +
                "Descendez à travers 3 profondeurs (-30m, -180m, -500m). Votre lampe torche réveille le Léviathan des Abysses qui vous poursuit tandis que votre Oxygène diminue.\n\n" +
                "Survivez à la poursuite, atteignez chaque Coffre Englouti et réussissez au moins 2 des 3 énigmes du Djinn pour gagner le trésor !"
            ),
            ["btn_quit"] = ("QUIT", "QUITTER"),
            ["btn_back"] = ("BACK", "RETOUR"),
            ["btn_menu"] = ("MENU", "MENU"),
            ["btn_retry"] = ("DIVE AGAIN", "REPLONGER"),
            ["btn_next"] = ("DIVE DEEPER", "PLONGER PLUS PROFOND"),
            ["btn_play_again"] = ("PLAY AGAIN", "REJOUER"),

            ["prefs_title"] = ("PREFERENCES", "PRÉFÉRENCES"),
            ["prefs_music"] = ("Ocean Ambience", "Musique / Ambiance"),
            ["prefs_sfx"] = ("Sound Effects", "Effets Sonores (SFX)"),
            ["prefs_diff"] = ("Dive Difficulty", "Difficulté de Plongée"),
            ["prefs_lang"] = ("Language", "Langue"),
            ["prefs_touch"] = ("Mobile Touch Swim Pad", "Commandes Tactiles (Mobile)"),
            ["diff_easy"] = ("Easy (Calm Sea)", "Facile (Mer Calme)"),
            ["diff_normal"] = ("Normal (Deep)", "Normal (Profond)"),
            ["diff_hard"] = ("Hard (Abyssal)", "Difficile (Abyssal)"),
            ["opt_on"] = ("ON", "ACTIVÉ"),
            ["opt_off"] = ("OFF", "DÉSACTIVÉ"),

            ["levels_title"] = ("SELECT DEPTH", "CHOISIR LA PROFONDEUR"),
            ["lvl1_name"] = ("Depth 1: Sunlit Shipwreck (-30m)", "Niveau 1 : L'Épave Ensoleillée (-30m)"),
            ["lvl2_name"] = ("Depth 2: The Twilight Trench (-180m)", "Niveau 2 : La Fosse Crépusculaire (-180m)"),
            ["lvl3_name"] = ("Depth 3: Sunken Palace of the Jinn (-500m)", "Niveau 3 : Le Palais Englouti du Djinn (-500m)"),

            ["hud_o2"] = ("O₂", "O₂"),
            ["hud_gold"] = ("Gold:", "Or :"),

            ["jinn_title"] = ("THE SEA JINN AWAKENS!", "LE DJINN DES MERS S'ÉVEILLE !"),
            ["jinn_intro"] = ("Answer at least 2 of 3 riddles to claim my treasure!", "Répondez à au moins 2 énigmes sur 3 pour gagner mon trésor !"),
            ["jinn_progress"] = ("Riddle {0} / 3   •   Correct: {1}", "Énigme {0} / 3   •   Bonnes réponses : {1}"),
            ["jinn_correct"] = ("\"Wise answer, mortal!\" (+150 Gold)", "\"Sage réponse, mortel !\" (+150 Or)"),
            ["jinn_wrong"] = ("\"Wrong! The abyss laughs at you...\"", "\"Faux ! Les abysses se moquent de toi...\""),

            ["gameover_title"] = ("LOST TO THE ABYSS", "PERDU DANS LES ABYSSES"),
            ["gameover_o2"] = ("Your oxygen tank ran empty before reaching the treasure.", "Votre bouteille d'oxygène s'est vidée avant d'atteindre le trésor."),
            ["gameover_monster"] = ("The Abyssal Sea Monster caught you! Keep swimming forward!", "Le Monstre Marin des Abysses vous a rattrapé ! Continuez à nager !"),
            ["gameover_jinn"] = ("You failed the Sea Jinn's trial (fewer than 2/3 correct). The chest vanished!", "Vous avez échoué à l'épreuve du Djinn (moins de 2/3). Le coffre a disparu !"),
            ["win_level_title"] = ("TREASURE CLAIMED!", "TRÉSOR REMPORTÉ !"),
            ["win_final_title"] = ("MASTER OF THE ABYSS!", "MAÎTRE DES ABYSSES !"),
            ["win_stats"] = ("Jinn Trial: {0}/3   |   Gold: {1}   |   O₂ Left: {2}%", "Épreuve du Djinn : {0}/3   |   Or : {1}   |   O₂ restant : {2}%"),

            ["l1_q1"] = ("\"I cover most of the Earth, I roar without a throat, and I hold sunken kings. What am I?\"", "\"Je couvre la majeure partie de la Terre, je rugis sans gorge et je garde les rois engloutis. Qui suis-je ?\""),
            ["l1_q1_a"] = ("The Ocean", "L'Océan"),
            ["l1_q1_b"] = ("A Desert", "Un Désert"),
            ["l1_q1_c"] = ("A Volcano", "Un Volcan"),

            ["l1_q2"] = ("\"I have a bed yet never sleep, a mouth yet never speak, and I always run to the sea. What am I?\"", "\"J'ai un lit mais je ne dors jamais, une bouche sans jamais parler, et je cours vers la mer. Qui suis-je ?\""),
            ["l1_q2_a"] = ("A Whale", "Une Baleine"),
            ["l1_q2_b"] = ("A River", "Une Rivière"),
            ["l1_q2_c"] = ("An Anchor", "Une Ancre"),

            ["l1_q3"] = ("\"Drop me when you need me, raise me when you leave. What am I?\"", "\"Tu me jettes quand tu as besoin de moi, et tu me remontes quand tu pars. Qui suis-je ?\""),
            ["l1_q3_a"] = ("A Sail", "Une Voile"),
            ["l1_q3_b"] = ("A Pearl", "Une Perle"),
            ["l1_q3_c"] = ("An Anchor", "Une Ancre"),

            ["l2_q1"] = ("\"I follow sailors at night, pull the ocean tides, yet have no light of my own. What am I?\"", "\"Je guide les marins la nuit, je tire les marées, mais je n'ai aucune lumière propre. Qui suis-je ?\""),
            ["l2_q1_a"] = ("A Lighthouse", "Un Phare"),
            ["l2_q1_b"] = ("The Moon", "La Lune"),
            ["l2_q1_c"] = ("A Compass", "Une Boussole"),

            ["l2_q2"] = ("\"I have cities with no houses, oceans with no water, and islands with no sand. What am I?\"", "\"J'ai des villes sans maisons, des océans sans eau et des îles sans sable. Qui suis-je ?\""),
            ["l2_q2_a"] = ("A Treasure Map", "Une Carte au Trésor"),
            ["l2_q2_b"] = ("A Mirage", "Un Mirage"),
            ["l2_q2_c"] = ("A Telescope", "Une Longue-Vue"),

            ["l2_q3"] = ("\"The more of me there is, the less you can see. What am I?\"", "\"Plus je suis présente dans les abysses, moins tu peux voir. Qui suis-je ?\""),
            ["l2_q3_a"] = ("Coral", "Le Corail"),
            ["l2_q3_b"] = ("Sunlight", "La Lumière"),
            ["l2_q3_c"] = ("Darkness", "L'Obscurité"),

            ["l3_q1"] = ("\"I am born in an oyster from a single grain of pain, prized by kings above gold. What am I?\"", "\"Je nais dans une huître d'un simple grain, prisée par les rois plus que l'or. Qui suis-je ?\""),
            ["l3_q1_a"] = ("A Pearl", "Une Perle"),
            ["l3_q1_b"] = ("A Shell", "Un Coquillage"),
            ["l3_q1_c"] = ("Sea Salt", "Le Sel Marin"),

            ["l3_q2"] = ("\"You cannot hold me for long, yet without me beneath the waves you will perish in minutes. What am I?\"", "\"Tu ne peux me retenir longtemps, mais sans moi sous les vagues tu péris en quelques minutes. Qui suis-je ?\""),
            ["l3_q2_a"] = ("Gold", "L'Or"),
            ["l3_q2_b"] = ("Breath / Air", "Le Souffle / L'Air"),
            ["l3_q2_c"] = ("A Compass", "Une Boussole"),

            ["l3_q3"] = ("\"FINAL RIDDLE: What always arrives, never stops, wears down sunken ships, yet cannot be touched?\"", "\"ÉNIGME FINALE : Qu'est-ce qui avance toujours, ne s'arrête jamais, use les épaves, mais ne peut être touché ?\""),
            ["l3_q3_a"] = ("A Current", "Un Courant"),
            ["l3_q3_b"] = ("A Shark", "Un Requin"),
            ["l3_q3_c"] = ("Time", "Le Temps"),
        };

        public static string Get(string key)
        {
            if (Table.TryGetValue(key, out var pair))
                return GameSettings.IsFrench ? pair.fr : pair.en;
            return key;
        }
    }
}
