


```plantuml
@startuml
package "uri http://www_univ-grenoble-alpes_fr/l3miage/medical"{

class Cabinet{
nom:Denomination
adresse: Adresse
infirmiers: Infirmiers
patients: Patients
}

class Infirmiers{
infirmier: Infirmier
}

class Infirmier{
id: Id
nom: Denomination
prénom: Denomination
photo: Photo
}

class Id{
[0-9]{3}
}

class Adresse{
étage: Etage
numéro: int
rue: Denomination
codePostale: CodePostale
ville: Denomination 
}
class Etage{
- min: 0
- max: 160
}



class Patients{
patient: Patient
}

class Patient{
nom: Denomination
prénom: Denomination
sexe: Sexe
naissance: date
numSecSocial: NumSecSocial
adresse: Adresse
visite: Visite
}

class Denomination{
[A-Za-zÀ-ÖØ-öø-ÿ ]*
}

enum Sexe{
M
F
}

class NumSecSocial{
([12])\d{2}(0[1-9]|1[0-2])(0[1-9]|[1-8]\d|9[0-5]|99)\d{3}\d{3}\d{2}
}

class Visite{
date: date
intervenant: Id
acte: Acte
}


class Acte{
id: Id

}




class CodePostale{
(0[1-9]|[1-9][0-9]|2A|2B|9[78])\d{3}
}

class Photo{
.*\.(png|jpg)
}

Cabinet *-- Infirmiers
Cabinet *-- Patients
Cabinet *-- Denomination
Infirmiers *-- Infirmier
Cabinet *-- Adresse
Patients *-- Patient
Patient *-- Sexe
Patient *-- NumSecSocial
Patient *-- Adresse
Patient *-- Visite
Infirmier *-- Photo
Acte *-- Id
Visite *-- Acte
Adresse *-- CodePostale

Adresse *-- Etage
Infirmier *-- Id
Visite *-- Id
Patient *-- Denomination
Infirmier *-- Denomination
Adresse  *-- Denomination
}

@enduml
```