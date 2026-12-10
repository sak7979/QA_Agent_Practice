@smoke
Feature: User login

  Scenario: User logs in with valid credentials
	Given the user opens the OrangeHRM login page
	When the user signs in with valid credentials
	Then the dashboard is displayed
