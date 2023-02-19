Author: Lindsey Peterson
Partner: None
Course: CS 3500, University of Utah, School of Computing
Github ID: lindseyp555
Repo: https://github.com/uofu-cs3500-spring23/spreadsheet-lindseyp555
Date: 18-2-2023
Project: Spreadsheet
Copyright: CS 3500 and Lindsey Peterson. This work may not be copied for use in Academic Coursework.

#Comments to evaluators:
I was originally using .Substring in SetContentsOfCell in the case of a formula, however the compiler told me
there was a simpler way so I used that instead

#Assignment specific topics:
Using formula and dependency graph to construct a class that holds spreadsheet data. Also made 
a cell class to hold the information in a cell. The cell has a name, contents, and value.

#Consulted peers:
Emma Luk
Ashlyn Hansen
Josh Wright

#References:
learn.Microsoft.com for more information on dictionaries.
csharp.net-tutorials.com for help using XmlWriter class.
educative.io for info on .Substring() method (see comments to evaluators)

#Examples of good software practice
Cell class holds the value of a cell which is updated by SetContentsOfCell. This makes it so the get value method
operates in O(1) time.
Cell class has its own XmlWriter method to help with abstraction, but also because name, contents, and value are 
more easily accessed from inside the cell class.