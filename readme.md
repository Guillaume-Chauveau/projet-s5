# ReadMe

# Explication du jeu : 

# Mécaniques et Eléments de Gameplay

* 1 - Le personnage jouable : Le personnage que l'on incarne, capable de se déplacer dans toutes les directions. éventuellement, il sera capable de faire des ruades. Le but, c'est d'éviter que les ennemis le touche.

* 2 - Le Curseur : Contrôlé par la souris, le curseur permet de pointer une direction afin de viser avec les armes. Il doit être indépendant de la direction de déplacement du personnage, pour mettre de tirer en arrière.

* 3 - Les Points d'EXP : Ces points sont lâchés par les ennemis. Ces point auront plusieurs niveaux, qui donnent plus d'expérience en fonction de leur niveau, mais étant plus rare aussi. ça pousse à investir dans la stat de chance, pour augmenter les chance de drop de meilleurs niveau, pour monter de niveau plus vite.

* 4 - La barre d'expérience :  C'est la jauge qui représente visuellement la progression de l'expérience. Quand elle est remplie, elle se vide, et on gagne un niveau. En gagnant un niveau, on tombe sur un écran de sélection, où on choisit une arme ou un bonus. Les niveaux demandent de plus en plus d'expérience au fil du temps.

* 5 - Les ennemis : Des ennemis, tout simplement. Ils apparaissent de tout autour, et se déplacent plus ou moins vites, font plus ou moins mal, sont plus ou moins résistant, et peuvent potentiellement tirer sur le joueur.

* 6 - Compteur de Kill/Pièces : C'est dans le nom, pour l'aspect kill. Les pièce sont une monnaie qui auront une chance d'être drop par les ennemis quand ils sont vaincus. Ces pièces permettent d'acheter des bonus ou des armes auprès des marchands entre les niveaux.

* 7 - Le Temps : Un Chrono montre le temps écoulé. Certains évènement se produisent à certain moment, par exemple le boss final de la salle pourrait apparaître tous les 10 minutes, ce genre de chose.

* 8 - Les Armes/ Accessoire : Les armes sont les objets les plus important à récupérer dans le jeu. Elles auront toutes des effets différents, comme des épées qui tourne autour du personnage, des éclair qui tombe à la position marquée par le curseur, un rayon laser qui part dans la direction pointé, etc.… Les armes auront des niveaux, allant par exemple de 1 à 10, augmentant leur stats, comme leur dégâts, leur zone d'effets, ce genre de chose. On aura un nombre limité d'arme à chaque run, forçant à bien choisir pour faire des bons combos, et tout ça. Les accessoires, quand a eu, sont des objets qui vont donner des effets bonus pour le joueur, comme lui donner des dégâts en plus, plus de vitesse, plus de chance, un familier qui attaque les ennemis avec lui, ou encore du vol de vie pour se soigner grâce à ses attaques.

* 9 - La Barre de PV : La vie du personnage. Quand il se fait toucher par un ennemi, il perd de la vie, quand il se fait toucher par un projectile ennemi, il perd de la vie. Quand on tombe à court de PV, on a perdu la partie. Des petit bonus pourront être drop par les ennemis, permettant de récupérer de la vie.

* 10 - Les obstacles : Des obstacles qui bloquent le joueur. Il ne peut pas les traverser, mais les ennemis le peuvent. Rien de particulier à dire, ils sont là pour pimenter un peu le jeu et augmenter les risques, forçant le joueur à diviser son attention pour ne pas foncer dans le mur. On pourra aussi envisager des pièges.

# Les Statistiques : 

Les différentes statistiques du joueur seront les suivantes :

* Les PV : Les Point de vie, assez explicite
* L'attaque : Permet d'augmenter les dégâts de toutes les armes
* La vitesse : Représente la vitesse de déplacement du personnage, lui permettant de fuir plus ou moins facilement
* La chance : La statistique de chance influence les taux de drop des ennemis et les chances de coups critiques.
* La vitesse d'attaquer (CD pour Cool Down) : La vitesse à laquelle les armes reproduisent leur attaque, par exemple, si l'épée tape toute les 2 secondes, avoir 50 % de Vitesse d'attaque divise le temps d'attente par 2, et l'épée tapera toutes les 1 secondes.


Les statistiques des ennemis :

* Les PV : Les Point de vie des ennemis, qui augmente au fur et à mesure du temps que dure la partie, pour gagner en difficulté.
* L'attaque : Les dégâts que les ennemis infligent au contact, qui augmente également au fil du temps, mais moins vite, pour éviter des défaites instantanées.
* La vitesse : Représente la vitesse de déplacement de l'ennemi. Elle augmente avec le temps, pour faire grandir la pression du joueur, qui devra soit les tuer plus vites, soit augmenter sa propre vitesse.

Eventuellement :
* La Fréquence de projectiles : Pour les ennemis qui tirent sur le joueur de loin. Cette valeur n'est pas vraiment vouée à augmenter drastiquement, pour éviter que ça devienne ingérable pour le joueur.

# La boucle de Gameplay : 

La boucle de Gameplay, ou déroulé de la partie, est assez simple, et peut être séparer en 3 partie principale :

* La plus grosse partie - Le Grind : La majorité de la partie. On apparaît, des ennemis arrivent, on les bas, on gagne en niveau, on se fait de meilleurs équipements pour tenir contre la horde d'ennemis grandissante en nombre et en puissance.

* La plus intense - Les Boss : Au bout d'un certain temps, en plus des ennemis qui arrivent constamment, un ennemis, plus gros, beaucoup plus puissant et résistant, apparaît : c'est le boss. Le but est maintenant de survivre à la horde et de battre le boss progressivement, jusqu'à enfin en venir à bout.

* La plus calme - Le Repos : Après avoir battu le boss, on reçoit de l'expérience et des pièces en récompense. On sort ensuite de la salle, par une porte, ou un portail, et on arrive dans une petite salle avec un marchant. Ce marchant peut nous soigner, nous donner des armes, des accessoires, et des gains de statistiques, mais ce ne sera pas gratuit : il faudra dépenser les pièces récupérer au cours de la partie. Un fois les achats terminés, on peut sortir de cette petite salle de pause, on se retrouve dans une nouvelle salle, et le mot "Boucle" prend tout son sens, car on est de retour à la partie "Grind".