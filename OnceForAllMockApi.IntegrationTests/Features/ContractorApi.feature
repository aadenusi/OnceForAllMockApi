Feature: Contractor API Integration Tests
  As a client of the Once For All Mock API
  I want to test the contractor endpoint
  So that I can ensure the API works correctly

  Background:
    Given the API is running at base URL

  Scenario Outline: Get contractor by valid id returns the correct values
    When I request contractor with ID "<contractorId>"
    Then the response status code should be 200
    And the contractor field "id" should be "<id>"
    And the contractor field "project_id" should be "<project_id>"
    And the contractor field "parent_contractor_id" should be "<parent_contractor_id>"
    And the contractor field "company_tax_id" should be "<company_tax_id>"
    And the contractor field "started_at" should be "<started_at>"
    And the contractor field "finished_at" should be "<finished_at>"

    Examples: 
	| contractorId               | id                         | project_id                 | parent_contractor_id       | company_tax_id | started_at | finished_at |
	| 01H3KVBK79F0B8FYD2YV85BHVF | 01H3KVBK79F0B8FYD2YV85BHVF | 01HA7B8F4SW8BMRD1RKZF6WNRV | 01H3KVBK79F0B8FYD2YV85BDDD | 04339985T      | 2001-01-01 | 2001-02-13  |
	| 02H3KVBK79F0B8FYD2YV85RFCD | 02H3KVBK79F0B8FYD2YV85RFCD | 02HA7B8F4SW8BMRD1RKZF6RXRT | 01H3KVBK79F0B8FYD2YV85BDDD | 04339985D      | 2001-01-01 | 2001-02-14  |

  Scenario Outline: Get contractor by valid invalidId returns 404 error Code
    When I request contractor with ID "<contractorId>"
    Then the response status code should be 404

     Examples: 
	| contractorId               |
	| 01H3KVBK79F0B8FYD2YV85BETD |