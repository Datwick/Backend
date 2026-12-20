USE `lernzeit`;

RENAME TABLE
  `subjects` TO `subject`,
  `sytem` TO `system`,
  `group` TO `learningGroup`,
  `user_has_permission` TO `userHasPermission`,
  `user_has_group` TO `userHasLearningGroup`,
  `question_has_group` TO `questionHasLearningGroup`,
  `user_has_progress_on_question` TO `userHasProgressOnQuestion`;

ALTER TABLE `user`
  RENAME COLUMN `class_id` TO `classId`;

ALTER TABLE `class`
  RENAME COLUMN `stufe` TO `grade`;

ALTER TABLE `subject`
  RENAME COLUMN `class_id` TO `classId`;

ALTER TABLE `question`
  RENAME COLUMN `user_id` TO `authorId`,
  RENAME COLUMN `subjects_id` TO `subjectId`;

ALTER TABLE `learningGroup`
  RENAME COLUMN `leader_id` TO `leaderId`;

ALTER TABLE `userHasPermission`
  RENAME COLUMN `user_id` TO `userId`,
  RENAME COLUMN `permission_id` TO `permissionId`;

ALTER TABLE `userHasLearningGroup`
  RENAME COLUMN `user_id` TO `userId`,
  RENAME COLUMN `group_id` TO `learningGroupId`;

ALTER TABLE `questionHasLearningGroup`
  RENAME COLUMN `question_id` TO `questionId`,
  RENAME COLUMN `group_id` TO `learningGroupId`;

ALTER TABLE `userHasProgressOnQuestion`
  RENAME COLUMN `progress_id` TO `progressId`,
  RENAME COLUMN `user_id` TO `userId`,
  RENAME COLUMN `question_id` TO `questionId`;

ALTER TABLE `system`
  RENAME COLUMN `systemId` TO `id`;
