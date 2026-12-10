@smoke
Feature: Dashboard navigation

  Scenario: Verify Admin navigation
	Given the user logs into OrangeHRM
	When the user navigates to Admin module
	Then the Admin page should be displayed
