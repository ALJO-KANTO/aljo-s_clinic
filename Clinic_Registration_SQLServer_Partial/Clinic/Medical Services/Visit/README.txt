CLINIC - DOCTOR STATION REDESIGN
================================

Files
  frmDoctor.cs
  frmDoctor.Designer.cs

Install
1. Back up both existing files in Clinic/Medical_Services/Visit.
2. Replace the contents of the two existing files with these files.
   Do not add a second frmDoctor class. Keep frmDoctor.resx and your
   existing project references unchanged.
3. Clean and rebuild the solution in Visual Studio.
4. Run Add New Visit, Update Visit Info and Visit Details modes.
5. Verify English and Arabic modes at your usual screen size, including
   1366 x 768. Test all visit and queue actions using test data first.

Design
- Compact navy header; patient, doctor, appointment and visit ID cards.
- Docked patient queue; date selector and patient-name search.
- Five tabs: Vitals Entry, Consultation, Services, Prescription, Lab tests.
- Responsive TableLayoutPanel layouts, compact grid style, bottom action bar.
- In Arabic, layout tables and queue position mirror; UI captions translate.
  Database status codes, column keys and entered data remain unchanged.
- The Next Patient workflow clears the temporary name search before fetching
  the full queue for the selected date.
- Lab selection count is updated when checked items change.

Scope
Existing clinical, prescription, service, lab, billing-related and save
logic is retained. No database migrations or new packages are required.
The prior provided source referenced ApplyModernDoctorDesign, mdChkToday,
mdQueueDate and MdFilterQueue without definitions in the supplied files.
These have been replaced with self-contained UI methods and controls.
If another partial class file exists, leave it in the project unless you
confirm it contains only obsolete optional design code.

Validation
Static checks: 103/103 original control fields and 31/31 original event
subscriptions retained; all event handlers resolve in the supplied sources.
The source has not been compiled or visually tested in the full Windows
application, because its solution, dependent assemblies, database and
Windows runtime were not provided.
