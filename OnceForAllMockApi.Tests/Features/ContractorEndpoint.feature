Feature: Contractor endpoint
  The contractor endpoint should return the mocked contractor details
  for the requested contractor id.

  Scenario: Retrieving a contractor by id returns the expected payload
    Given the contractor id is "01H3KVBK79F0B8FYD2YV85BHVF"
    When I send the contractor GET request
    Then the response status code should be 200
    And the contractor payload should contain:
      | field                | value                        |
      | id                   | 01H3KVBK79F0B8FYD2YV85BHVF   |
      | project_id           | 01HA7B8F4SW8BMRD1RKZF6WNRV   |
      | parent_contractor_id | 01H3KVBK79F0B8FYD2YV85BDDD   |
      | company_tax_id       | 04339985T                   |
      | started_at           | 2001-01-01                  |
      | finished_at          | 2001-02-13                  |
