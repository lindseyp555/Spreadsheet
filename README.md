Author: Lindsey Peterson
Partner: None
Start date: 14-Jan-2023
Course: CS 3500, University of Utah, School of Computing
Github ID: lindseyp555
Repo: https://github.com/uofu-cs3500-spring23/spreadsheet-lindseyp555
Commit Date: 3-Mar-2023
Solution: Spreadsheet
Copyright: CS 3500 and Lindsey Peterson. This work may not be copied for use in Academic Coursework.

#Overview of the spreadsheet functionality
So far, the spreadsheet solution can evaluate infix expressions. As of A3, the spreadsheet can evaluate
infix expressions with variable and normalize guidelines set by the user with input funcs. Also now uses doubles.
It can also evaluate these formulas in the order necessary when there are dependencies. Using the Formula
and dependency graph classes, the spreadsheet class can create cells and hold data inside them. It can determine
the dependencies in the cells that hold data. Keeps track of all the cells, their values, and their contents. 
Can now save a spreadsheet and open a spreadsheet from an existing file using xml.

#Time expenditures
Assignment 1: predicted time: 12 hours Actual time: approx. 3 hours learning visual studio and C#, approx. 5 hours writing code and testing
Assignment 2: predicted time: 10 hours Actual time: approx 3 hours implementing and 4 hours debugging
Assignment 3: predicted time: 8 hours Actual time: approx 4 hours implementing and 4 hours debugging
Assignment 4: predicted time: 8 hours Actual time: approx 4 hours implementing and 3 hours debugging and getting help from TAs
Assignment 5: predicted time: 10 hours Actual time: approx 5 hours implementing and 6 hours debugging
Assignment 6: predicted time: 12 hours Actual time: approx 14 hours

#Examples of good software practice
Complexity: cell class holds the value of a cell which is updated by SetContentsOfCell. This makes it so the get value method
operates in O(1) time. There would be no need to reevaluate a formula over and over again if the value is not changing, so
holding on to the value makes the process more efficient.

Encapsulation: The list of cells that the spreadsheet has is private to restrict the types of changes that can happen to it.
If it was public, who knows what a user might try to do with it, and that could mess up the dependency graph. Speaking of the
dependency graph, the dependency graph is also private to prevent a user from adding dependencies that don't make sense.

DRY: I have implemented a CheckValidVariableName helper method so that I don't have to type out the regular expression in several
places in the spreadsheet class. Having one method to check the variable name makes it so that if I need to change it, I only have
to change it in one spot.