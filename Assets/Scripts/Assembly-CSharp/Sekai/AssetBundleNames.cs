using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using CP;
using Cysharp.Text;
using Sekai.Core;
using Sekai.Movie;
using Sekai.Mysekai;

namespace Sekai
{
	public class AssetBundleNames
	{
		public enum Size
		{
			S,
			M
		}

		public const int ACTIONSET_ASSETBUNDLE_GROUP_RANGE = 100;

		public const int LIVETALK_ASSETBUNDLE_GROUP_RANGE = 100;

		public const string MYSEKAI_SHADER_NAME = "mysekai/shader";

		public const string UI_SMARTPHONE_NAME = "ui/smartphone";

		public const string UI_NOTE_NAME = "ui/note";

		public const string UI_PROFILE_NAME = "ui/profile";

		public const string COLORFUL_PASS_BANNER_NAME = "shop";

		public const string UNIQUE_SCENARIO_SE_SUFFIX = "_se";

		public const string EVENT_STORY_SCENARIO_SE_NAME = "scenario_se";

		private const string AREA_BUNDLE_NAME_BASE = "area/{0}";

		private const string AREA_RELEASED_THUMBNAIL_BUNDLE_NAME_BASE = "area/released_thumbnail/area{0}";

		private const string AREA_ITEM_BUNDLE_NAME_BASE = "areaitem/{0}";

		private const string AREA_DECORATION_BUNDLE_NAME_BASE = "area/area_decoration/{0}";

		private const string ACTIONSET_BUNDLE_NAME_BASE = "actionset/group{0}";

		private const string ACTIONSET_SCENARIO_BUNDLE_NAME_BASE = "scenario/actionset/group{0}";

		public const string ACTIONSET_VOICE_BUNDLE_NAME_BASE = "sound/actionset/voice/{0}";

		private const string LIVE2D_MODEL_BUNDLE_NAME_BASE = "live2d/model/{0}";

		private const string LIVE2D_MOTION_BUNDLE_NAME_BASE = "live2d/motion/{0}";

		private const string SCENARIO_BGM_BUNDLE_NAME_BASE = "sound/scenario/bgm/{0}";

		private const string MEMBER_STILL_BUNDLE_NAME_BASE = "character/member/{0}";

		private const string MEMBER_SMALL_BUNDLE_NAME_BASE = "character/member_small/{0}";

		private const string MEMBER_CUT_OUT_BUNDLE_NAME_BASE = "character/member_cutout/{0}";

		private const string MEMBER_CUT_OUT_TRM_BUNDLE_NAME_BASE = "character/member_cutout_trm/{0}";

		private const string MEMBER_GACHA_BUNDLE_NAME_BASE = "character/member_gacha/{0}";

		public const string MEMBER_SMALL_NAME_BUNDLE_NAME = "character/small_name";

		private const string CHARACTER_SCENARIO_DATA_BUNDLE_NAME = "character/scenario_data";

		private const string CHARACTER_THUMBNAIL_BUNDLE_NAME_BASE = "thumbnail/chara";

		private const string MUSIC_JACKET_THUMBNAIL_BUNDLE_NAME_BASE = "thumbnail/music_jacket";

		private const string MUSIC_JACKET_BUNDLE_NAME_BASE = "music/jacket/{0}";

		private const string MUSIC_SHORT_BUNDLE_NAME_BASE = "music/short/{0}";

		private const string AREAITEM_THUMBNAIL_BUNDLE_NAME_BASE = "thumbnail/areaitem";

		private const string MATERIAL_THUMBNAIL_BUNDLE_NAME_BASE = "thumbnail/material";

		private const string COMMON_MATERIAL_THUMBNAIL_BUNDLE_NAME_BASE = "thumbnail/common_material";

		private const string MATERIAL_EXCHANGE_THUMBNAIL_BUNDLE_NAME = "thumbnail/material_exchange";

		private const string PRACTICE_TICKET_THUMBNAIL_BUNDLE_NAME_BASE = "thumbnail/practice_ticket";

		private const string SKILL_PRACTICE_TICKET_THUMBNAIL_BUNDLE_NAME_BASE = "thumbnail/skill_practice_ticket";

		private const string SKILL_GACHA_TICKET_THUMBNAIL_BUNDLE_NAME = "thumbnail/gacha_ticket";

		private const string SERIAL_CODE_ITEM_THUMBNAIL_BUNDLE_NAME = "thumbnail/serial_code_item";

		private const string TOTAL_POWER_THUMBNAIL_BUNDLE_NAME = "thumbnail/total_power";

		private const string ANOTHER_3DMV_CUT_IN_THUMBNAIL_BUNDLE_NAME = "thumbnail/another_cut_in";

		public const string UNIT_SETIMAGE_BUNDLE_NAME = "unit/set_image";

		private const string GACHA_ITEM_THUMBNAIL_BUNDLE_NAME = "thumbnail/gacha_item";

		private const string BOOST_ITEM_THUMBNAIL_BUNDLE_NAME_BASE = "thumbnail/boost_item";

		private const string BOOST_PRESENT_THUMBNAIL_BUNDLE_NAME_BASE = "thumbnail/boost_present";

		private const string VIRTUAL_LIVE_ITEM_THUMBNAIL_BUNDLE_NAME = "thumbnail/virtual_live_item";

		private const string COMMON_EVENT_THUMBNAIL_BUNDLE_NAME_BASE = "thumbnail/common_event/{0}";

		private const string STORY_CHAPTERIMAGE_CELL_BUNDLE_NAME_BASE = "story/chapter_image/{0}";

		public const string STORY_EPISODE_IMAGE_BUNDLE_NAME = "story/episode_image/{0}";

		public const string STORY_TITLE_IMAGE_BUNDLE_NAME = "story/title_image/{0}";

		public const string STORY_BACKGROUND_BUNDLE_NAME_BASE = "story/background/{0}";

		private const string GACHA_SCREEN_BUNDLE_NAME_BASE = "gacha/{0}/screen";

		public const string GACHA_SEKAI_EFFECT_BUNDLE_NAME = "gacha/back_gacha_effect/screen";

		private const string GACHA_LOGO_BUNDLE_NAME = "gacha/{0}/logo";

		private const string COLLECTION_GACHA_LOGO_BUNDLE_NAME = "gacha/collection/logo/{0}";

		private const string GACHA_GAUGE_RESOURCE_BUNDLE_NAME = "gacha/gacha_gauge/{0}";

		public const string GACHA_METADATA_BUNDLE_NAME = "gacha/meta_data";

		public const string FAVORITE_CHARACTER_GACHA_ANIMATION_BUNDLE_NAME = "gacha/favorite_character_gacha/animation";

		private const string SCENARIO_BACKGROUND_BUNDLE_NAME_BASE = "scenario/background/{0}";

		private const string SCENARIO_MOVIE_BUNDLE_NAME_BASE = "scenario/movie/{0}";

		private const string SCENARIO_EFFECT_BUNDLE_NAME_BASE = "scenario/effect/{0}";

		private const string SCENARIO_SE_BUNDLE_NAME_BASE = "sound/scenario/se/{0}";

		private const string COSTUME_THUMBNAIL_BUNDLE_NAME_BASE = "thumbnail/costume";

		public const string CHARACTER_SELECT_IMAGE_BUNDLE_NAME = "character/character_select";

		public const string CHARACTER_SD_THUMBNAIL_L_BUNDLE_NAME = "character_sd_l";

		public const string CHARACTER_SELECT_SMALL_IMAGE_BUNDLE_NAME = "character/character_select_small";

		private const string WORLDMAP_BG_BUNDLE_NAME_BASE = "worldmap/background/{0}";

		private const string WORLDMAP_CONTENT_BUNDLE_NAME_BASE = "worldmap/contents/{0}";

		private const string WORLDMAP_CONTENT_REALWORLD_OVERLAY_BUNDLE_NAME_BASE = "worldmap/real_overlay_object/{0}";

		private const string HOME_BANNER_BUNDLE_NAME_BASE = "home/banner/{0}";

		private const string AVATAR_COSTUME_THUMBNAIL_BUNDLE_NAME = "thumbnail/avatar_costume";

		private const string AVATAR_ACCESSORY_THUMBNAIL_BUNDLE_NAME = "thumbnail/avatar_accessory";

		private const string AVATAR_COORDINATE_THUMBNAIL_BUNDLE_NAME = "thumbnail/avatar_coordinate";

		private const string AVATAR_MOTION_THUMBNAIL_BUNDLE_NAME = "thumbnail/avatar_motion";

		private const string AVATAR_MOTION_TRIM_THUMBNAIL_BUNDLE_NAME = "thumbnail/avatar_motion_trim";

		private const string PENLIGHT_THUMBNAIL_BUNDLE_NAME = "thumbnail/penlight";

		private const string COLLECTION_THUMBNAIL_BUNDLE_NAME = "thumbnail/collection";

		private const string COLLECTION_GACHA_TOP_BUNDLE_NAME = "gacha/collection/top/{0}";

		private const string COLLECTION_GACHA_RESALE_BUNDLE_NAME = "gacha/collection/resale/{0}";

		private const string COLLECTION_GACHA_SPIN_ANIMATION_BUNDLE_NAME = "gacha/collection/animation";

		private const string COLLECTION_GACHA_RESULT_ITEM_BUNDLE_NAME = "gacha/collection/result";

		private const string TUTORIAL_IMAGE_BUNDLE_NAME_BASE = "tutorial/{0}";

		public const string TUTORIAL_UNIT_SELECT_BUNDLE_NAME = "tutorial/unit_select";

		public const string TUTORIAL_VIRTUAL_SINGER_ICON_BUNDLE_NAME = "tutorial/virtual_singer_icon";

		public const string UNITSTORY_SCENARIO_BUNDLE_NAME = "scenario/unitstory/{0}";

		public const string UNITSTORY_VOICE_BUNDLE_NAME = "sound/scenario/voice/{0}";

		public const string TUTORIALSTORY_VOICE_BUNDLE_NAME = "sound/tutorial_scenario/voice/{0}";

		public const string SPECIALSTORY_SCENARIO_BUNDLE_NAME = "scenario/special/{0}";

		public const string SPECIALSTORY_VOICE_BUNDLE_NAME = "sound/scenario/voice/{0}";

		public const string CARDSTORY_SCENARIO_BUNDLE_NAME = "scenario/unitstory/{0}";

		public const string CARDSTORY_VOICE_BUNDLE_NAME = "sound/card_scenario/voice/{0}";

		public const string PROFILESTORY_VOICE_BUNDLE_NAME = "sound/scenario/voice/{0}";

		public const string SCENARIO_PART_VOICE_BUNDLE_NAME = "sound/scenario/part_voice/{0}";

		public const string SCENARIO_START_APP_PART_VOICE_BUNDLE_NAME = "sound/scenario/voice/{0}";

		public const string PART_VOICE_BUNDLE_NAME_FORMAT = "part_voice_{0}_{1}";

		public const string SUB_CHARACTER_PART_VOICE_BUNDLE_NAME_FORMAT = "part_voice_{0}";

		public const string SYSTEM_LIVE2D_VOICE_BUNDLE_NAME = "sound/system_live2d/voice/{0}";

		public const string SYSTEM_VOICE_BUNDLE_NAME = "sound/system/voice/{0}";

		public const string GACHA_VOICE_BUNDLE_NAME = "sound/gacha/get_voice/{0}";

		public const string TUTORIAL_SOUND_BUNDLE_NAME = "sound/tutorial";

		public const string TUTORIAL_SLIDE_BUNDLE_PATH = "tutorial/slide/";

		public const string TUTORIAL_SLIDE_BUNDLE_NAME = "tutorial/slide/{0}";

		public const string TUTORIAL_SLIDE_START_APP_BUNDLE_PATH = "tutorial_slide/";

		public const string TUTORIAL_MOVIE_BUNDLE_NAME = "tutorial/movie/{0}";

		public const string TUTORIAL_BALLOON_BUNDLE_NAME = "tutorial/balloon";

		public const string AREA_SD_BUNDLE_NAME = "area_sd/{0}";

		public const string AREA_BGM_BUNDLE_NAME = "sound/area_bgm/{0}";

		public const string HONOR_BUNDLE_NAME = "honor/{0}";

		public const string RANK_LIVE_HONOR_BUNDLE_NAME = "rank_live/honor/{0}";

		public const string BONDS_HONOR_WORD_BUNDLE_NAME = "bonds_honor/word/{0}";

		public const string BONDS_HONOR_CHARACTER_BUNDLE_NAME = "bonds_honor/character/{0}";

		public const string HONOR_FRAME_BUNDLE_NAME = "honor_frame/{0}";

		public const string HONOR_BACKGROUND_BUNDLE_NAME = "honor_background/{0}";

		public const string HONOR_WORD_BUNDLE_NAME = "honor_word/{0}";

		public const string HONOR_MEDAL_BUNDLE_NAME = "honor_medal/medal";

		public const string STAMP_BUNDLE_NAME = "stamp/{0}";

		public const string STAMP_BALLOON_BUNDLE_NAME = "stamp_balloon";

		private const string STAMP_BALLOON_NAME_BASE = "balloon_stamp_{0:D2}";

		public const string MULTI_ROOM_BUNDLE_NAME = "multi_room/{0}";

		private const string RESOURCE_BOX_THUMBNAIL_BUNDLE_NAME_BASE = "thumbnail/resource_box";

		private const string GACHA_EFFECT_BUNDLE_NAME = "effect_asset/gacha";

		public const string GACHA_OBTAIN_PRIZE_BUNDLE_NAME = "effect_asset/gacha_obtain_prize";

		public const string GACHA_TIMELINE_MAIN_BUNDLE_NAME = "live_pv/sp/gacha/main";

		public const string GACHA_TIMELINE_CHARACTER_BUNDLE_NAME = "live_pv/sp/gacha/model/character";

		public const string GACHA_TIMELINE_STAGE_BUNDLE_NAME = "live_pv/sp/gacha/model/stage";

		public const string GACHA_TIMELINE_EFFECT_BUNDLE_NAME = "live_pv/sp/gacha/effect";

		public const string GACHA_TIMELINE_TIMELINE_BUNDLE_NAME = "live_pv/sp/gacha/timeline";

		public const string GACHA_TIMELINE_SIGNAL_BUNDLE_NAME = "live_pv/sp/gacha/signal";

		private const string CHARACTER_LABEL_BUNDLE_NAME = "character/label";

		private const string CHARACTER_LABEL_VERTICAL_BUNDLE_NAME = "character/label_vertical";

		private const string CHARACTER_LABEL_HORIZONTAL_BUNDLE_NAME = "character/label_horizontal";

		private const string CHARACTER_NAME_ALPHABET_BUNDLE_NAME = "character/name_alphabet";

		private const string CHARACTER_FULL_NAME_LINE_BUNDLE_NAME = "character/full_name_line";

		private const string CHARACTER_TRIM_BUNDLE_NAME = "character/trim";

		private const string CHARACTER_CARD_FRAME_NAME_BUNDLE_NAME = "character/cardframe_name";

		public const string MULTI_ROOM_PANEL_FILENAME = "panel";

		public const string CARD_SUFFIX_NORMAL_NAME = "_normal";

		public const string CARD_SUFFIX_AFTER_TRAINING_NAME = "_after_training";

		public const string CARD_CUTOUT_NORMAL_NAME = "normal";

		public const string CARD_CUTOUT_AFTER_TRAINING_NAME = "after_training";

		public const string CARD_NORMAL_NAME = "card_normal";

		public const string CARD_AFTER_TRAINING_NAME = "card_after_training";

		public const string MAIN_HONOR_NAME_BASE = "main{0}";

		public const string SUB_HONOR_NAME_BASE = "sub{0}";

		private const string CHARACTER_HORIZONRAL_LABEL_NAME_BASE = "chr_name_h_{0}";

		private const string CHARACTER_VERTICAL_LABEL_NAME_BASE = "chr_v_lb_{0}";

		private const string CHARACTER_HORIZONTAL_LABEL_NAME_BASE = "chr_h_lb_{0}";

		private const string UNIT_BACKGROUND_BUNDLE_NAME = "unit_background";

		private const string UNIT_BACKGROUND_NAME_BASE = "bg_{0}";

		private const string LIVE_MUSIC_BUNDLE_NAME_BASE = "music/long/{0}";

		private const string LIVE_MUSIC_SCORE_BUNDLE_NAME_BASE = "music/music_score/{0}";

		private const string LIVE_MC_BUNDLE_NAME_BASE = "virtual_live/mc/{0}";

		private const string SHADER_GROUP_BUNDLE_NAME_BASE = "shader/{0}";

		private const string LIVE_MV_DATA_BUNDLE_NAME_BASE = "live_pv/mv_data/{0}";

		private const string VIRTUAL_LIVE_OVERRIDE_COST_ICON_BUNDLE_NAME_BASE = "virtual_live/override_cost/icon/";

		private const string LIVE_TIMELINE_BUNDLE_NAME_BASE = "live_pv/timeline/{0}/{1}";

		private const string LIVE_STAGE_MODEL_BUNDLE_NAME_BASE = "live_pv/model/stage/{0}";

		private const string LIVE_STAGE_OVERRIDE_TEXTURE_BUNDLE_NAME_BASE = "live_pv/model/stage_override_texture/{0}";

		private const string LIVE_STAGE_DECORATION_MODEL_BUNDLE_NAME_BASE = "live_pv/model/stage_decoration/{0}";

		private const string LIVE_STAGE_PENLIGHT_MODEL_BUNDLE_NAME_BASE = "live_pv/model/penlight/{0}";

		private const string LIVE_CAMERA_DECORATION_MODEL_BUNDLE_NAME_BASE = "live_pv/model/camera_decoration/{0}";

		private const string LIVE_CHARACTER_FACE_MODEL_BUNDLE_NAME_BASE = "live_pv/model/character/face/{0}";

		private const string LIVE_CHARACTER_BODY_MODEL_BUNDLE_NAME_BASE = "live_pv/model/character/body/{0}/{1}";

		private const string LIVE_CHARACTER_COLOR_TEXTURE_BUNDLE_NAME_BASE = "live_pv/model/character/color_variation/body/{0}/{1}/{2}";

		private const string LIVE_CHARACTER_HEAD_OPTIONAL_BUNDLE_NAME_BASE = "live_pv/model/character/head_optional/{0}";

		private const string LIVE_CHARACTER_HEAD_OPTIONAL_COLOR_TEXTURE_BUNDLE_NAME_BASE = "live_pv/model/character/color_variation/head_optional/{0}/{1}";

		private const string LIVE_CHARACTER_WATER_EYE_PRESET_TABLE_NAME_BASE = "live_pv/model/character_settings/water_eye_preset";

		private const string LIVE_WATER_CAUSTICS_BUNDLE_NAME_BASE = "live_pv/model/water_caustics";

		private const string LIVE_MESH_FLARE_PARA_BUNDLE_NAME_BASE = "live_pv/model/mesh_flare_para/textures/{0}";

		private const string LIVE_MESH_FLARE_PARA_CONTROLLER_NAME_BASE = "live_pv/model/mesh_flare_para/common";

		private const string LIVE_SEKAI_LENS_FLARE_MEGA_PRESETS_NAME_BASE = "live_pv/model/sekai_lens_flare/presets/mega_presets/mega_atlas";

		private const string LIVE_HEIGHT_FOG_NAME_BASE = "live_pv/model/height_fog/{0}";

		private const string LIVE_MUSIC_ITEM_BUNDLE_NAME_BASE = "live_pv/model/music_item/{0}";

		private const string STREAMING_LIVE_MUSIC_ITEM_BUNDLE_NAME_BASE = "streaming_live/model/music_item/{0}";

		public const string ONE_FRAME_COMIC_BASE = "comic/one_frame";

		public const string TIPS_IMAGE_BASE = "tips/image";

		private const string LIVE_2DMODE_BACKGROUND_BUNDLE_NAME = "live/2dmode/background/{0}";

		private const string EFFECT_LESSON_BUNDLE_NAME = "effect_asset/lesson/default";

		private const string CHARACTER_RANK_EXP_THUMBNAIL_BUNDLE_NAME = "thumbnail/character_rank_exp";

		public const string PROFILESTORY_BUNDLE_NAME = "scenario/profile";

		public const string TUTORIALSTORY_BUNDLE_NAME = "scenario/tutorial_story";

		public const string NORMAL_LOGINBONUS = "loginbonus/normal";

		public const string EVENT_LOGINBONUS = "loginbonus/event/{0}";

		public const string BEGINNER_LOGINBONUS = "loginbonus/beginner";

		public const string LOGINBONUS_ADDITIONAL_ASSET = "loginbonus/additional_asset/{0}/{1}";

		public const string MENU_SE_NAME = "sound/menu/menu_common";

		public const string NORMAL_AREA_BGM_NAME = "normal_area";

		public const string MENU_BGM_NAME_BASE = "sound/menu/menu_bgm/{0}";

		public const string CHEERFUL_CARNIVAL_BGM_NAME_BASE = "sound/cheerful_carnival/bgm/{0}";

		public const string LOBBY_BGM_NAME_BASE = "sound/virtual_live/lobby_bgm/{0}";

		private const string UNIT_STORY_SCREEN_IMAGE_BASE = "unit_story/{0}/screen_image";

		private const string UNIT_STORY_BGM_ASSETBUNDLE_BASE = "unit_story/{0}/bgm";

		private const string EVENT_STORY_SCREEN_IMAGE_BASE = "event_story/{0}/screen_image";

		private const string EVENT_STORY_EPISODE_IMAGE_BASE = "event_story/{0}/episode_image";

		private const string EVENT_STORY_SCENARIO_BASE = "event_story/{0}/scenario";

		public const string EVENT_LOGO_BASE = "event/{0}/logo";

		public const string EVENT_SCREEN_BASE = "event/{0}/screen";

		public const string EVENT_ICON_BASE = "event/{0}/icon";

		public const string EVENT_POP_BASE = "event/{0}/pop";

		public const string EVENT_SLIDE_BASE = "event/{0}/slide";

		public const string EVENT_BGM_BASE = "event/{0}/bgm";

		public const string EVENT_TEAM_IMAGE_BASE = "event/{0}/team_image";

		private const string GACHA_SE_BUNDLE_NAME_BASE = "gacha/sound/se/{0}";

		public const string STORY_CATEGORY_SELECT_SCREEN_NAME = "story/category_select";

		public const string CHARACTER_CONTENT_SELECT_SCREEN_NAME = "character/content_select";

		private const string VIRTUAL_LIVE_TIMELINE_BUNDLE_NAME_BASE = "live_pv/virtual_live/timeline/{0}/{1}";

		private const string VIRTUAL_LIVE_ADDON_SETTINGS_NAME_BASE = "virtual_live/virtual_live_addon_settings/{0}/{1}";

		private const string VIRTUAL_LIVE_MUSIC_EXTENSION_NAME_BASE = "virtual_live/live/music_extension_model/{0}";

		public const string CUSTOM_PROFILE_COLLECTION_BASE = "custom_profile/collection/{0}";

		public const string CUSTOM_PROFILE_CHARACTER_ICON_BASE = "custom_profile/character_icon/{0}";

		public const string CUSTOM_PROFILE_USER_INTERFACE_ICON_BASE = "custom_profile/user_interface_icon/{0}";

		public const string CUSTOM_PROFILE_MATERIAL_BASE = "custom_profile/material/{0}";

		public const string CUSTOM_PROFILE_TEMPLATE_NAME = "custom_profile/template";

		public const string CUSTOM_PROFILE_FONT_NAME_BASE = "custom_profile/font";

		public const string CUSTOM_PROFILE_SHAPE_NAME_BASE = "custom_profile/shape";

		public const string CUSTOM_PROFILE_COLLECTION_EMA = "custom_profile/other/ema";

		public const string CUSTOM_PROFILE_COLLECTION_AMULET = "custom_profile/other/amulet";

		public const string GACHA_RESOURCE_ICON = "gacha/icon";

		public const string GACHA_CARD_SUPPLY_LABEL = "gacha/supply_label";

		private const string VIRTUAL_LIVE_AVATAR_MAP_BUNDLE_NAME_BASE = "virtual_live/avatar_map/{0}";

		private const string VIRTUAL_LIVE_NAV_MESH_BUNDLE_NAME_BASE = "virtual_live/nav_mesh/{0}";

		private const string STREAMING_LIVE_TICKET_BUNDLE_NAME_BASE = "streaming_live/live_ticket/{0}";

		private const string STREAMING_LIVE_ITEM_THUMBNAIL_NAME_BASE = "thumbnail/streaming_live";

		private const string PAMPHLET_ITEM_THUMBNAIL_NAME_BASE = "thumbnail/virtual_live_pamphlet";

		private const string VIRTUAL_LIVE_PAMPHLET_BUNDLE_NAME_BASE = "virtual_live/pamphlet/{0}";

		private const string STREAMING_LIVE_STAGE_MODEL_BUNDLE_NAME_BASE = "streaming_live/model/stage/{0}";

		private const string STREAMING_LIVE_STAGE_PROP_MODEL_BUNDLE_NAME_BASE = "streaming_live/model/stage_prop/{0}";

		private const string STREAMING_LIVE_STAGE_OBJECT_MODEL_BUNDLE_NAME_BASE = "streaming_live/model/stage_object/{0}";

		private const string STREAMING_LIVE_DATA_BUNDLE_NAME_BASE = "streaming_live/data/{0}";

		private const string STREAMING_LIVE_MUSIC_BUNDLE_NAME_BASE = "streaming_live/music/{0}";

		private const string STREAMING_LIVE_SE_BUNDLE_NAME_BASE = "streaming_live/se/{0}";

		private const string STREAMING_LIVE_LOBBY_SE_BUNDLE_NAME_BASE = "streaming_live/lobby/se/{0}";

		private const string STREAMING_LIVE_TIMELINE_BUNDLE_NAME_BASE = "streaming_live/timeline/{0}";

		private const string STREAMING_LIVE_VIDEO_BUNDLE_NAME_BASE = "streaming_live/video/{0}";

		private const string STREAMING_LIVE_SHORT_TIMELINE_BUNDLE_NAME_BASE = "streaming_live/short_timeline/{0}";

		private const string STREAMING_LIVE_ARCHIVE_NAME_BASE = "streaming_live/archive/{0}";

		private const string MOB_AVATAR_MODEL_BUNDLE_NAME_BASE = "streaming_live/mob_avatar/model/{0}";

		private const string MOB_AVATAR_MOTION_BUNDLE_NAME_BASE = "streaming_live/mob_avatar/motion/{0}";

		private const string IN_GAME_VOICE_FILE_NAME = "ingameVoice";

		public const string RANK_MATCH_GRADE_FILE_NAME = "rank_match/grade";

		public const string RANK_MATCH_SEASON_FILE_NAME = "rank_match/season";

		private const string LIMITED_TITLE_NAME_BASE = "title_screen/{0}";

		private const string CHARACTER_ARCHIVE_BG_AREA_SMALL = "character_archive/bg_area_small";

		private const string CHARACTER_ARCHIVE_MYSEKAI_TALK_BG = "character_archive/mysekai_talk/{0}";

		private const string COMMON_BG_AREA = "area/common_bg";

		private const string STAMP_MISSION_CAMPAIGN_HOME_BUTTON_ICON_BUNDLE_NAME = "stamp_mission_campaign_home_button_icons";

		private const string STAMP_MISSION_CAMPAIGN_BUTTON_ICON_BASE = "stamp_mission_home_button_";

		private const string STAMP_MISSION_PATH = "stamp_mission/";

		private const string STAMP_MISSION_CARD_CELL = "prefab/stamp_card_cell";

		private const string STAMP_MISSION_SELECT_CARD_CELL = "prefab/stamp_card_select_cell";

		private const string STAMP_MISSION_MISSION_START_ANIMATION = "prefab/fx_mission_start";

		private const string STAMP_MISSION_STAMP_SHEET_PATH = "prefab/sheet/";

		private const string STAMP_MISSION_STAMP_SHEET_ICON_PATH = "prefab/icon/";

		private const string EVENT_MISSION_COMPLETE_ICON_PATH = "mission/event_mission/complete_icon";

		private const string BEGINNER_MISSION_COMPLETE_ICON_PATH = "mission/beginner_mission/complete_icon";

		public const string EXCHANGE_TOP = "exchange/top";

		private const string EXCHANGE_HOME_BUTTON_ICON_BUNDLE_NAME = "exchange/home_button";

		private const string PAID_VIRTUAL_LIVE_THUMBNAIL_PATH = "paid_virtual_live/thumbnail/{0}/icon";

		private const string PAID_VIRTUAL_LIVE_KEY_VISUAL_PATH = "paid_virtual_live/thumbnail/{0}/key_visual";

		private const string PAID_VIRTUAL_LIVE_BACKGROUND_PATH = "paid_virtual_live/bg/{0}";

		private const string CAMPAIGN_PATH = "campaign/{0}";

		private const string FRIEND_INVITATION_CAMPAIGN_CONTENT = "prefab/friend_invitation_campaign_content";

		public const string SOLO_TRANSITION_EFFECT_BUNDLE_NAME = "effect_asset/live/solo_transition";

		public const string RESULT_BACK_GROUND_FILE_NAME_BASE = "bg_result_{0}";

		public const string RESULT_BACK_GROUND_BUNDLE_NAME_BASE = "live/result/bg/bg_result_{0}";

		public const string RESULT_BACK_GROUND_DIRECTORY_NAME = "live/result/bg/";

		public const string AREA_IMAGE_DIRECTORY_NAME = "area_image/";

		private const string AREA_IMAGE_BUNDLE_NAME = "area_image/area_image_{0}";

		public const string AREA_IMAGE_FILE_NAME = "area_image_{0}";

		public const string GACHA_RESULT_BG_ASSET_BUNDLE_NAME = "gacha/bg";

		public const string GACHA_RESULT_BG_FILE_NAME = "bg_gacha_result";

		private const string AD_REWARD_LIST_THUMBNAIL_BUNDLE_NAME_BASE = "thumbnail/ad_reward";

		private const string AD_REWARD_PRESENT_THUMBNAIL_BUNDLE_NAME_BASE = "thumbnail/ad_reward_present";

		public const string TICKET_ICON_FILE_NAME = "ticket_icon";

		public const string TICKET_AFTER_EVENT_ICON_FILE_NAME = "ticket_after_event_icon";

		public const string WORLD_TREE_ASSET_BUNDLE_NAME_BASE = "area_sd/{0}";

		public const string WORLD_TREE_EFFECT_ASSET_BUNDLE_NAME_BASE = "area_sd/world_link_effect/{0}";

		private const string SERIAL_CODE_ASSET_BUNDLE_NAME_BASE = "serial_code";

		private const string OUT_OF_RING_AREA_TRANSITION_ANIMATION_BUNDLE_NAME = "worldmap/contents/collaboration/area{0}";

		public const string OUT_OF_RING_AREA_TRANSITION_ANIMATION_FILE_NAME = "effect_area_in";

		public const string UI_PARTS_CHARACTER_ICON_ASSET_BUNDLE_NAME_BASE = "character_icon/";

		private const string MYSEKAI_MISSION_PASS_BUNDLE_NAME_BASE = "crystal_shop/thumbnail/{0}";

		public const string PENLIGHT_ICON_ASSET_BUNDLE_NAME = "virtual_live/icon_penlight_atlas";

		public const string UNIT_ICON_ATLAS_ASSET_BUNDLE_NAME = "virtual_live/live_unit_icon_atlas";

		public const string COMMON_ICON_ATLAS_ASSET_BUNDLE_NAME = "common_icon";

		public const string COMMON_ICON_ATLAS_FILE_NAME = "common_icon_atlas";

		public const string CRYSTAL_SHOP_EXTERNAL_LINK_BUNDLE_NAME = "crystal_shop/external_link";

		public const string PLAYER_FRAME_BUNDLE_NAME = "player_frame/{0}/{1}/{2}";

		public const string PLAYER_FRAME_COMBINATION_BUNDLE_NAME = "player_frame/{0}/{1}/{2}/{3}";

		public const string PLAYER_FRAME_THUMBNAIL_BUNDLE_NAME = "thumbnail/player_frame";

		public const string PLAYER_FRAME_THUMBNAIL_ASSET_NAME = "player_frame_{0}";

		private const string VIRTUAL_LIVE_TRANSITION_ITEM_THUMBNAIL_ASSET_BUNDLE_NAME = "thumbnail/virtual_live_transition_item";

		private const string MUSIC_COLLABORATION_RHYTHM_GAME_ASSET_BUNDLE_NAME_BASE = "music_collabo/rhythm_game/";

		private const string MUSIC_COLLABORATION_OUT_GAME_ASSET_BUNDLE_NAME_BASE = "music_collabo/out_game/";

		private const string OFFICIAL_MUSIC_SCORE_BUNDLE_NAME_BASE = "score_maker/custom_score/";

		private static HeadCostume3dAssetbundleType[] specialHeadAssetTypes = new HeadCostume3dAssetbundleType[3]
		{
			HeadCostume3dAssetbundleType.head_all,
			HeadCostume3dAssetbundleType.head_front,
			HeadCostume3dAssetbundleType.head_back
		};

		public const string MYSEKAI_RULE_SLIDE_NAME = "mysekai/rule_slide/";

		public const string MYSEKAI_TUTORIALSTORY_BUNDLE_NAME = "mysekai/scenario/scenario/prologue";

		public const string MYSEKAI_TUTORIALSTORY_SCENARIO_ID = "mysekai_prologue";

		public const string MYSEKAI_TUTORIALSTORY_VOICE_BUNDLE_NAME = "mysekai/scenario/voice/prologue";

		public const string MYSEKAI_TALK_SCENARIO = "mysekai/talk/scenario";

		public const string FIXTURE_REACTION_DATA = "mysekai/system/fixture_reaction_data";

		public const string MYSEKAI_CHARACTER_ALONE_ACTION = "mysekai/character_alone_action";

		public const string MYSEKAI_VOICE = "mysekai/talk/voice/";

		public const string MYSEKAI_BGM = "mysekai/sound/bgm";

		public const string MYSEKAI_FIXTURE_BUNDLE_NAME = "mysekai/fixture/";

		public const string MYSEKAI_FIXTURE_TIMELINE_BUNDLE_NAME = "mysekai/fixture_timeline/";

		public const string MYSEKAI_FIXTURE_THUMBNAIL_BUNDLE_NAME = "mysekai/thumbnail/fixture/";

		public const string MYSEKAI_SURFACE_APPEARANCE_THUMBNAIL_BUNDLE_NAME = "mysekai/thumbnail/surface_appearance/";

		public const string MYSEKAI_CHARACTER_BUNDLE_NAME = "mysekai/character/";

		public const string MYSEKAI_CUSTOM_FIXTURE_ATTACH_BUNDLE_NAME = "mysekai/custom_fixture_attach/";

		public const string MYSEKAI_ACRYLIC_STAND_TEXTURE_BUNDLE_NAME = "mysekai/acrylic_stand_texture/";

		public const string MYSEKAI_MATERIAL_THUMBNAIL_BUNDLE_NAME = "mysekai/thumbnail/material/";

		public const string MYSEKAI_MATERIAL_PREVIEW_BUNDLE_NAME = "mysekai/item_preview/material/";

		public const string MYSEKAI_FIXTURE_PREVIEW_BUNDLE_NAME = "mysekai/item_preview/fixture/";

		public const string MYSEKAI_TOOL_THUMBNAIL_BUNDLE_NAME = "mysekai/thumbnail/tool/";

		public const string MYSEKAI_PHENOMENA_THUMBNAIL_BUNDLE_NAME = "mysekai/thumbnail/phenomena/";

		public const string MYSEKAI_ITEM_THUMBNAIL_BUNDLE_NAME = "mysekai/thumbnail/item/";

		public const string MYSEKAI_ITEM_PREVIEW_BUNDLE_NAME = "mysekai/item_preview/item/";

		public const string MYSEKAI_TOOL_PREVIEW_BUNDLE_NAME = "mysekai/item_preview/tool/";

		public const string MYSEKAI_PLAYERSTATUS_THUMBNAIL_BUNDLE_NAME = "mysekai/thumbnail/player_status/";

		public const string MYSEKAI_CATEGORY_ICON_BUNDLE_NAME = "mysekai/icon/category_icon/";

		public const string MYSEKAI_TAB_ICON_BUNDLE_NAME = "mysekai/icon/tab_icon/";

		public const string MYSEKAI_SYSTEM_ICON_BUNDLE_NAME = "mysekai/icon/system_icon/";

		public const string MYSEKAI_ACTION_ICON_BUNDLE_NAME = "mysekai/icon/action_icon/";

		public const string MYSEKAI_UNIT_ICON_BUNDLE_NAME = "mysekai/icon/unit_icon/";

		public const string MYSEKAI_EVENT_ICON_BUNDLE_NAME = "mysekai/icon/event_icon";

		public const string MYSEKAI_HARVEST_ICON_BUNDLE_NAME = "mysekai/icon/harvest_icon";

		public const string MYSEKAI_SITE_FIELD_BUNDLE_NAME = "mysekai/site/field/";

		public const string MYSEKAI_SITE_HARVEST_OBJECT_NAME = "mysekai/site/field/object/";

		public const string MYSEKAI_SITE_MAP_TEXTURE = "mysekai/site/sitemap/texture";

		public const string MYSEKAI_SITE_MAP_PREFAB = "mysekai/site/sitemap/prefab";

		public const string MYSEKAI_TOOL_NAME = "mysekai/tool/";

		public const string MYSEKAI_PLAYER_MOTION_NAME = "mysekai/player/motion/{0}";

		public const string MYSEKAI_EMOTICON_NAME = "mysekai/effect/emoticon/";

		public const string MYSEKAI_COMMON_SE_NAME = "mysekai/sound/se/se_mysekai";

		public const string MYSEKAI_SE_NAME = "mysekai/sound/se/{0}";

		public const string MYSEKAI_TUTORIAL_VOICE = "mysekai/talk/voice/tutorial";

		public const string MYSEKAI_BGM_NAME = "mysekai/sound/bgm/{0}";

		public const string MYSEKAI_ENVIRONMENT_COMMON_NAME = "mysekai/site/environment/common";

		public const string MYSEKAI_FENCE_ROAD_PREVIEW_ASSET = "mysekai/site/my_room_asset/mdl_pre001_preview_base1";

		public const string MYSEKAI_ENVIRONMENT_NAME_BASE = "mysekai/site/environment/{0:D3}";

		public const string MYSEKAI_EFFECT_PATH = "mysekai/effect/";

		public const string MYSEKAI_VISIT_TOP_BUTTON_NAME = "mysekai/visit/top_button";

		public const string MYSEKAI_GATE_THUMBNAIL_BUNDLE_NAME = "mysekai/thumbnail/gate/";

		public const string MYSEKAI_GATE_LARGE_THUMBNAIL_BUNDLE_NAME = "mysekai/thumbnail/gate_large/";

		public const string MYSEKAI_HOUSE_BUNDLE_NAME = "mysekai/site/house/lv_{0:D2}";

		public const string MYSEKAI_FLOOR_APPEARANCE_PREVIEW_BUNDLE_NAME = "mdl_preview_floor";

		public const string MYSEKAI_FENCE_ROAD_PREVIEW_BUNDLE_NAME = "mdl_pre001_preview_base1";

		public const string MYSEKAI_WALL_APPEARANCE_PREVIEW_BUNDLE_NAME = "mdl_preview_wall";

		public const string MYSEKAI_SPACE_WALL_PREVIEW_BUNDLE_NAME = "mdl_viewer_env0006_window_window1";

		public const string MYSEKAI_SPACE_WALL_BUNDLE_NAME = "mdl_env0006_window_window1";

		public const string MYSEKAI_WATER_WINDOW_PREVIEW_BUNDLE_NAME = "mdl_viewer_env0009_window_window1";

		public const string MYSEKAI_WATER_WINDOW_BUNDLE_NAME = "mdl_env0009_window_window1";

		public const string MYSEKAI_CLASSROOM_WINDOW1_PREVIEW_BUNDLE_NAME = "mdl_viewer_ext0033_window_window1";

		public const string MYSEKAI_CLASSROOM_WINDOW1_BUNDLE_NAME = "mdl_ext0033_window_window1";

		public const string MYSEKAI_CLASSROOM_WINDOW2_PREVIEW_BUNDLE_NAME = "mdl_viewer_ext0033_window_window2";

		public const string MYSEKAI_CLASSROOM_WINDOW2_BUNDLE_NAME = "mdl_ext0033_window_window2";

		public const string MYSEKAI_DEFAULT_MY_ROOM_ASSET_BUNDLE_NAME = "mysekai/site/my_room_asset/common";

		public const string MYSEKAI_MY_ROOM_SKIN_ASSET_BUNDLE_NAME = "mysekai/site/field/my_room_asset/skin";

		public const string MYSEKAI_BIRTHDAY_END_CHARACTER_MOTION_ASSET_BUNDLE_NAME = "mysekai/birthday/birthday_end_character_motion_data_list";

		public const string MYSEKAI_HOUSE_NAVIGATION_MESH_BUNDLE_NAME = "mysekai/site/house/navigation_mesh";

		public const string MYSEKAI_INFO_SCREEN_BUNDLE_NAME = "mysekai/ui/mysekai_info";

		public const string MYSEKAI_BGM_SELECT_BUNDLE_NAME = "mysekai/ui/mysekai_bgm_select";

		public const string MYSEKAI_CONVERT_FURNITURE_BUNDLE_NAME = "mysekai/ui/mysekai_convert_furniture";

		public const string MYSEKAI_HOUSING_COMPETITION_BUNDLE_NAME = "mysekai/ui_anim/mysekai_housing_competition";

		public const string MYSEKAI_HOUSING_COMPETITION_BACK_NUMBER_BUNDLE_NAME = "mysekai/ui/mysekai_housing_competition_back_number";

		public const string MYSEKAI_HOUSING_COMPETITION_REVIEW_BUNDLE_NAME = "mysekai/ui_anim/fx_mysekai_housing_competition_review";

		public const string MYSEKAI_HOUSE_TRANSITION_EFFECT_BUNDLE_NAME = "mysekai/mysekai_house_transition";

		public const string MYSEKAI_RANK_UP_BUNDLE_NAME = "mysekai/mysekai_rank_up";

		public const string MYSEKAI_MISSION_COMPLETE_BUNDLE_NAME = "mysekai/ui_anim/mysekai_mission_complete";

		public const string MYSEKAI_MISSION_COMPLETE_STAMP_BUNDLE_NAME = "mysekai/ui_anim/mysekai_mission_complete_stamp";

		public const string MYSEKAI_MISSION_START_BUNDLE_NAME = "mysekai/ui_anim/mysekai_mission_start";

		public const string MYSEKAI_MISSION_CLEAR_BUNDLE_NAME = "mysekai/ui_anim/fx_mysekai_mission_clear";

		public const string MYSEKAI_BULK_HARVEST_GAUGE_CHARGE_BUNDLE_NAME = "mysekai/ui_anim/bulk_harvest_gauge_charge";

		public const string MYSEKAI_PHOTO_SHOT_BUNDLE_NAME = "mysekai/ui/mysekai_photo_shot";

		public const string MYSEKAI_PHOTO_ALBUM_BUNDLE_NAME = "mysekai/ui/mysekai_photo_album";

		public const string MYSEKAI_PHOTO_MENU_BUNDLE_NAME = "mysekai/ui/mysekai_menu";

		public const string MYSEKAI_PRESET_BUNDLE_NAME = "mysekai/ui/mysekai_preset";

		public const string MYSEKAI_SKETCH_BUNDLE_NAME = "mysekai/ui/mysekai_sketch";

		public const string MYSEKAI_PHOTO_FRAME_PREVIEW_BUNDLE_NAME_BASE = "mysekai/photo_frame/preview/";

		public const string MYSEKAI_PHOTO_FRAME_THUMBNAIL_BUNDLE_NAME_BASE = "mysekai/photo_frame/thumbnail/";

		public const string MYSEKAI_PHOTO_EFFECT_THUMBNAIL_BUNDLE_NAME_BASE = "mysekai/photo_effect/thumbnail/";

		public const string MYSEKAI_MUSIC_RECORD_SOUNDTRACK_JACKET_BUNDLE_NAME_BASE = "mysekai/music_record_soundtrack/jacket/";

		public const string MYSEKAI_SECRET_SHOP_BUNDLE_NAME = "mysekai/ui/mysekai_secret_shop";

		public const string MYSEKAI_GATE_BUNDLE_NAME = "mysekai/ui/mysekai_gate";

		public const string MYSEKAI_SITE_ENVIRONMENT_COMMON_BUNDLE_NAME = "mysekai/effect/site/environment/{0}/common";

		public const string MYSEKAI_SITE_ENVIRONMENT_GLOBAL_BUNDLE_NAME = "mysekai/effect/site/environment/{0}/global";

		public const string MYSEKAI_SITE_ENVIRONMENT_UNIQUE_BUNDLE_NAME = "mysekai/effect/site/environment/{0}/unique/{1}";

		public const string MYSEKAI_HARVEST_ANIMATION_BUNDLE_NAME = "mysekai/player/motion/unique";

		public const string MYSEKAI_SEKAIMISSION_BUNDLE_NAME = "mysekai/mysekai_mission";

		public const string MYSEKAI_SITE_MOVE_EFFECT_BUNDLE_NAME = "mysekai/effect/site/harvest/action/{0}";

		public const string MYSEKAI_FIXTURE_EFFECT_BUNDLE_NAME = "mysekai/effect/site/home/";

		public const string MYSEKAI_CUTSCENE_ASSET_BUNDLE_NAME = "mysekai/cut_scene/{0}";

		public const string MYSEKAI_SOME_CHARACTER_COMMUNICATION_BUNDLE_NAME = "mysekai/some_character_communication";

		public const string MYSEKAI_CHARACTER_MOTION_NAME = "mysekai/character_motion";

		public const string MYSEKAI_TRADEMACHINE_UP_THUMB_NAME = "item_convertfurniture_lvup";

		public const string MYSEKAI_SEKAIRANK_EXP_THUMB_NAME = "item_mysekairankexp";

		public const string MYSEKAI_FIXTURE_POSSESSION_THUMB_NAME = "item_fixture_storageadd";

		public const string MYSEKAI_MATERIAL_POSSESSION_THUMB_NAME = "item_material_storageadd";

		public const string MYSEKAI_TALK_VOICE_BUNDLE_NAME_FORMAT = "mysekai/talk/voice/{0}";

		public const string MYSEKAI_TALK_TUTORIAL_VOICE_BUNDLE_NAME_FORMAT = "mysekai/talk/tutorial/voice/{0}";

		public const string MYSEKAI_TALK_BIRTHDAY_VOICE_BUNDLE_NAME_FORMAT = "mysekai/talk/birthday/voice/{0}";

		public const string MYSEKAI_TALK_PART_VOICE_BUNDLE_NAME_FORMAT = "mysekai/talk/part_voice/{0}";

		public const string MYSEKAI_PART_VOICE_BUNDLE_NAME_FORMAT = "mysekai_part_voice_{0}_{1}";

		public const string MYSEKAI_SUB_CHARACTER_PART_VOICE_BUNDLE_NAME_FORMAT = "mysekai_part_voice_{0}";

		public const string MYSEKAI_SYSTEM_ICON_SAVE_LAYOUT = "icon_editmode_wh";

		public const string MYSEKAI_VISIT_ICON_BUNDLE_NAME = "mysekai/icon/visit_icon";

		public const string MYSEKAI_OTHER_PLAYER_VISIT_ICON_NAME = "icon_playervisit_wh";

		public const string MYSEKAI_OWNER_PLAYER_VISIT_ICON_NAME = "icon_ownercomeback_wh";

		public const string MYSEKAI_OWNER_PLAYER_OUT_ICON_NAME = "icon_ownerout_wh";

		public const string NPC_LEAVED_FOR_BIRTHDAY_PARTY_ICON_NAME = "icon_birthday_wh";

		public const string NPC_LEAVE_FOR_MYSEKAI_HOUSING_COMPETITION_CAPTURE_ICON_NAME = "icon_housing_competition_wh";

		public const string MYSEKAI_BLUEPRINT_ICON_NAME = "icon_blueprint";

		public const string MYSEKAI_FLOOR_APPEARANCE_THUMB_NAME = "tex_{0}_floor_appearance_{1}";

		public const string MYSEKAI_WALL_APPEARANCE_THUMB_NAME = "tex_{0}_wall_appearance_{1}";

		public const string AVATAR_TOOL_BUNDLE_NAME = "mysekai/player_tool_model/";

		public const string AVATAR_TOOL_HAMMER_FILE_NAME = "tonkachi";

		public const string AVATAR_TOOL_SAW_FILE_NAME = "saw";

		public const string AVATAR_TOOL_KANNA_FILE_NAME = "planer";

		public const string AVATAR_TOOL_SPRAY_FILE_NAME = "spray";

		public const string AVATAR_TOOL_BRUSH_FILE_NAME = "brush";

		public const string AVATAR_TOOL_MEMO_FILE_NAME = "memo";

		public const string AVATAR_TOOL_PENCIL_FILE_NAME = "pencil";

		public const string AVATAR_TOOL_DRAWING_BOARD_FILE_NAME = "mdl_site_tool_drawingboard01";

		public const string AVATAR_TOOL_SKETCH_PENCIL_FILE_NAME = "mdl_site_tool_pencil01";

		public const string AVATAR_TOOL_CHEKI_FILE_NAME = "cheki";

		public const string MY_SEKAI_ASSET_BUNDLE_PATH = "Assets/Sekai/AssetBundle/Resources/OnDemand/mysekai";

		public const string MYSEKAI_BIRTHDAY_PARTY_ASSET_BUNDLE_PATH = "mysekai/birthday";

		public const string MYSEKAI = "mysekai";

		public const string CHARACTER = "mysekai/character";

		public const string CHARACTER_MOTION = "mysekai/character_motion";

		public const string FIXTURE = "mysekai/fixture";

		public const string EMOTICON = "mysekai/effect/emoticon";

		public const string SITE_BASE = "mysekai/site/base";

		public const string SITE_OBJECT = "mysekai/site/object";

		public const string SCENARIO = "mysekai/talk/scenario";

		public const string VOICE = "mysekai/talk/voice";

		public const string TOOL_MODEL = "mysekai/tool";

		public const string THUMBNAIL = "mysekai/thumbnail";

		public const string THUMBNAIL_FIXTURE = "mysekai/thumbnail/fixture";

		public const string THUMBNAIL_MATERIAL = "mysekai/thumbnail/material";

		public const string THUMBNAIL_TOOL = "mysekai/thumbnail/tool";

		public const string THUMBNAIL_ITEM = "mysekai/thumbnail/item";

		public const string SE = "mysekai/sound/se/se_mysekai";

		public const string FIXTURE_SE = "mysekai/sound/se/fixture/{0}";

		public const string BGM = "mysekai/sound/bgm";

		public const string COMMON_EFFECT = "mysekai/effect/common";

		public const string FIXTURE_EFFECT = "mysekai/effect/fixture";

		public const string COMMON_EFFECT_MATERIAL = "mysekai/effect/common_material";

		public const string CHARACTER_SETTINGS = "mysekai/character_settings";

		public const string PLAYER_COMMON_MOTION = "mysekai/player/motion/common";

		public const string PLAYER_MOTION = "mysekai/player/motion";

		public const string CUT_SCENE = "mysekai/cut_scene";

		public const string FIXTURE_COMMON_MOTION = "mysekai/fixture_common_animation/{0}";

		public const string SOME_CHARACTER_COMMUNICATION = "mysekai/some_character_communication";

		public static readonly char ASSET_NAME_SEPARATOR = '_';

		public static readonly string ONDEMAND_ASSET_PATH = "Assets/Sekai/AssetBundle/Resources/OnDemand/";

		public static readonly string MYSEKAI_ASSET_PATH = ONDEMAND_ASSET_PATH + "mysekai/";

		public static readonly string FIXTURE_ASSET_PATH = MYSEKAI_ASSET_PATH + "fixture/";

		public static readonly string FIXTURE_TIMELINE_ASSET_PATH = MYSEKAI_ASSET_PATH + "fixture_timeline/";

		public static readonly string CUSTOM_FIXTURE_ATTACH_ASSET_PATH = MYSEKAI_ASSET_PATH + "custom_fixture_attach/";

		public static readonly string ACRYLIC_STAND_TEXTURE_ASSET_PATH = MYSEKAI_ASSET_PATH + "acrylic_stand_texture/";

		public static readonly string EMOTICON_ASSET_PATH = MYSEKAI_ASSET_PATH + "effect/emoticon/";

		public static readonly string TOOL_MODEL_ASSET_PATH = MYSEKAI_ASSET_PATH + "tool/";

		public static readonly string CHARACTER_ASSET_PATH = MYSEKAI_ASSET_PATH + "character/";

		public static readonly string CHARACTER_MOTION_PATH = MYSEKAI_ASSET_PATH + "character_motion/";

		public static readonly string BASE_SITE_ASSET_PATH = MYSEKAI_ASSET_PATH + "site/base/";

		public static readonly string SITE_OBJECT_ASSET_PATH = MYSEKAI_ASSET_PATH + "site/object/";

		public static readonly string HARVEST_OBJECT_ASSET_PATH = MYSEKAI_ASSET_PATH + "site/field/object/";

		public static readonly string VOICE_ASSET_PATH = MYSEKAI_ASSET_PATH + "talk/voice/";

		private static readonly string THUMBNAIL_ASSET_PATH = MYSEKAI_ASSET_PATH + "thumbnail/";

		public static readonly string THUMBNAIL_FIXTURE_ASSET_PATH = THUMBNAIL_ASSET_PATH + "fixture/";

		public static readonly string THUMBNAIL_MATERIAL_ASSET_PATH = THUMBNAIL_ASSET_PATH + "material/";

		public static readonly string THUMBNAIL_TOOL_ASSET_PATH = THUMBNAIL_ASSET_PATH + "tool/";

		public static readonly string THUMBNAIL_ITEM_ASSET_PATH = THUMBNAIL_ASSET_PATH + "item/";

		public static readonly string THUMBNAIL_PHENOMENA_ASSET_PATH = THUMBNAIL_ASSET_PATH + "phenomena/";

		public static readonly string THUMBNAIL_PLAYER_STATUS_ASSET_PATH = THUMBNAIL_ASSET_PATH + "player_status/";

		public static readonly string SE_DATA_ASSET_PATH = MYSEKAI_ASSET_PATH + "sound/se/se_mysekai";

		public static readonly string FIXTURE_SE_DATA_ASSET_PATH = MYSEKAI_ASSET_PATH + "sound/se/fixture/";

		public static readonly string BGM_DATA_ASSET_PATH = MYSEKAI_ASSET_PATH + "sound/bgm/";

		public static readonly string EFFECT_ASSET_PATH = MYSEKAI_ASSET_PATH + "effect/";

		public static readonly string EFFECT_COMMON_ASSET_PATH = EFFECT_ASSET_PATH + "common/";

		public static readonly string EFFECT_FIXTURE_ASSET_PATH = EFFECT_ASSET_PATH + "fixture/";

		public static readonly string EFFECT_COMMON_MATERIAL_ASSET_PATH = EFFECT_ASSET_PATH + "common_material";

		public static readonly string EFFECT_SITE_ENVIRONMENT_ASSET_PATH = EFFECT_ASSET_PATH + "site/environment/";

		public static readonly string EFFECT_SITE_ENVIRONMENT_COMMON_KEY = "common";

		public static readonly string EFFECT_SITE_ENVIRONMENT_GLOBAL_KEY = "global";

		public static readonly string EFFECT_SITE_ENVIRONMENT_UNIQUE_KEY = "unique";

		public static readonly string PLAYER_ASSET_PATH = MYSEKAI_ASSET_PATH + "player/";

		public static readonly string PLAYER_UNIQUE_MOTION_ASSET_PATH = PLAYER_ASSET_PATH + "motion/unique";

		public static readonly string CUT_SCENE_ASSET_PATH = MYSEKAI_ASSET_PATH + "cut_scene/";

		public static readonly string CHARACTER_SETTING_ASSET_PATH = MYSEKAI_ASSET_PATH + "character_settings";

		public static readonly string CHARACTER_KEY = "01_character";

		public static readonly string STATIC_KEY = "03_static";

		public static readonly string STACK_DATA_MESH_PREFIX = "Nav_";

		public static readonly string MOTION_AREA_MESH_PREFIX = "motion_area_";

		public static readonly string BIRTHDAY_AREA_MESH_PREFIX = "birthday_area_";

		public static readonly string ADD_GRID_MESH_PREFIX = "add_grid_";

		public static readonly string PLAYER_CHARACTERISTIC_ID = "u000";

		public static readonly string PLAYER_CHARACTERISTIC_WORD = "player";

		public static readonly string COMMON_FIXTURE_ANIMATION_PATH = MYSEKAI_ASSET_PATH + "fixture_common_animation/";

		public static readonly string SOME_CHARACTER_COMMUNICATION_ASSETBUNDLE_NAME = MYSEKAI_ASSET_PATH + "some_character_communication";

		public static readonly string MYSEKAI_MY_ROOM_SKIN_ASSET_BUNDLE_PATH = ONDEMAND_ASSET_PATH + "mysekai/site/field/my_room_asset/skin/";

		public static readonly string MYSEKAI_BIRTHDAY_END_CHARACTER_MOTION_ASSET_BUNDLE_PATH = ONDEMAND_ASSET_PATH + "mysekai/birthday/birthday_end_character_motion_data_list";

		public const string ACTION_POINT_START_NAME = "loc_start";

		public const string ACTION_POINT_END_NAME = "loc_end";

		public const string MYSEKAI_TUTORIAL_LAYOUT_GUIDE_ASSET_BUNDLE_NAME = "mysekai/layout_guide";

		public const string MYSEKAI_TUTORIAL_LAYOUT_GUIDE_ASSET_NAME = "TutorialHousingGuideData";

		public const string MYSEKAI_TUTORIAL_LAYOUT_NAVIGATION_ASSET_BUNDLE_NAME = "mysekai/layout_navigation";

		public const string MYSEKAI_TUTORIAL_LAYOUT_NAVIGATION_ASSET_NAME = "TutorialHousingNavigationData";

		public const string MYSEKAI_FIXTURE_GUIDE_EFFECT1 = "fx_fixture_put_mark_01";

		public const string MYSEKAI_FIXTURE_GUIDE_EFFECT2 = "fx_fixture_put_mark_02";

		public static readonly string[] ITEM_DIRECTORY_NAMES = new string[10] { "01_sri", "02_out", "03_con", "04_sou", "05_gre", "06_eat", "07_sys", "08_min", "09_clb", "10_other" };

		public static readonly string[] MODEL_DIRECTORY_NAMES = new string[3] { "01_character", "02_item", "03_static" };

		public static string GetAreaName(string bundleName)
		{
			return $"area/{bundleName}";
		}

		public static string GetAreaReleasedThumbnailName(int areaId)
		{
			return $"area/released_thumbnail/area{areaId}";
		}

		public static string GetAreaItemName(string bundleName)
		{
			return $"areaitem/{bundleName}";
		}

		public static string GetAreaDecorationName(string bundleName)
		{
			return $"area/area_decoration/{bundleName}";
		}

		public static string GetAreaSDName(string bundleName)
		{
			string text = $"area_sd/{bundleName}";
			if (global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.ExistsBundleFile(text))
			{
				return text;
			}
			return string.Format("area_sd/{0}", "sd_21miku_normal");
		}

		public static string GetAreaBGMName(string bundleName)
		{
			return $"sound/area_bgm/{bundleName}";
		}

		public static string GetActionSetName(int actionSetId)
		{
			return $"actionset/group{(int)(((long)((ulong)(actionSetId * 1374389535L) >> 37 << 37) >> 37) & 0xFFFFFFFFL) + (int)((ulong)(actionSetId * 1374389535L) >> 63)}";
		}

		public static string GetActionSetScenarioName(int actionSetId)
		{
			return $"scenario/actionset/group{(int)(((long)((ulong)(actionSetId * 1374389535L) >> 37 << 37) >> 37) & 0xFFFFFFFFL) + (int)((ulong)(actionSetId * 1374389535L) >> 63)}";
		}

		public static string GetActionSetScenarioVoiceName(string scenarioId)
		{
			return $"sound/actionset/voice/{scenarioId}";
		}

		public static string GetLive2DModelName(string bundleName)
		{
			return $"live2d/model/{bundleName}";
		}

		public static string GetLive2DMotionName(string bundleName)
		{
			return $"live2d/motion/{bundleName}";
		}

		public static string GetScenarioBgmName(string bundleName)
		{
			return $"sound/scenario/bgm/{bundleName}";
		}

		public static string GetMemberStillName(string bundleName)
		{
			return $"character/member/{bundleName}";
		}

		public static string GetMemberSmallName(string bundleName)
		{
			return $"character/member_small/{bundleName}";
		}

		public static string GetMemberCutOutName(string bundleName)
		{
			return $"character/member_cutout/{bundleName}";
		}

		public static string GetMemberCutoutFileName(UserCard userCard)
		{
			return (!(userCard.defaultImage == "special_training")) ? "normal" : "after_training";
		}

		public static string GetMemberCutoutFileName(string defaultImage)
		{
			return (!(defaultImage == "special_training")) ? "normal" : "after_training";
		}

		public static string GetMemberTrimingFileName(string defaultImage)
		{
			return (!(defaultImage == "special_training")) ? "card_normal_trim" : "card_after_training_trim";
		}

		public static string GetCharacterThumbnailName()
		{
			return "thumbnail/chara";
		}

		public static string GetMusicJacketThumbnailName()
		{
			return "thumbnail/music_jacket";
		}

		public static string GetMusicJacketName(string bundleName)
		{
			return $"music/jacket/{bundleName}";
		}

		public static string GetMusicShortName(string bundleName)
		{
			string text = $"music/short/{bundleName}";
			if (global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.ExistsBundleFile(text))
			{
				return text;
			}
			return string.Format("music/short/{0}", "dummy");
		}

		public static string GetMusicShortFileName(string bundleName)
		{
			string bundleName2 = $"music/short/{bundleName}";
			string text = bundleName + "_short";
			return (!global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.ExistsBundleFile(bundleName2)) ? "test_bgm" : text;
		}

		public static string GetAreaitemThumbnailName()
		{
			return "thumbnail/areaitem";
		}

		public static string GetMaterialThumbnailName()
		{
			return "thumbnail/material";
		}

		public static string GetCommonMaterialThumbnailName()
		{
			return "thumbnail/common_material";
		}

		public static string GetMaterialExchangeThumbnailName()
		{
			return "thumbnail/material_exchange";
		}

		public static string GetPracticeTicketThumbnailName()
		{
			return "thumbnail/practice_ticket";
		}

		public static string GetSkillPracticeTicketThumbnailName()
		{
			return "thumbnail/skill_practice_ticket";
		}

		public static string GetGachaTicketThumbnailName()
		{
			return "thumbnail/gacha_ticket";
		}

		public static string GetTotalPowerThumbnailName()
		{
			return "thumbnail/total_power";
		}

		public static string GetAnother3DMVCutInThumbnailBundleName()
		{
			return "thumbnail/another_cut_in";
		}

		public static string GetGachaItemThumbnailName()
		{
			return "thumbnail/gacha_item";
		}

		public static string GetCostumeThumbnailName()
		{
			return "thumbnail/costume";
		}

		public static string GetCostumeThumbnailFileName(MasterCostume3DDataModel masterCostume)
		{
			return $"{masterCostume.AssetBundleName}";
		}

		public static string GetCostumeThumbnailFileName(MasterCostume3DModel costume3DModel)
		{
			return $"{costume3DModel.thumbnailAssetbundleName}";
		}

		public static string GetAvatarCostumeThumbnailName()
		{
			return "thumbnail/avatar_costume";
		}

		public static string GetAvatarAccessoryThumbnailName()
		{
			return "thumbnail/avatar_accessory";
		}

		public static string GetAvatarCoordinateThumbnailName()
		{
			return "thumbnail/avatar_coordinate";
		}

		public static string GetAvatarMotionThumbnailName()
		{
			return "thumbnail/avatar_motion";
		}

		public static string GetAvatarMotionTrimThumbnailName()
		{
			return "thumbnail/avatar_motion_trim";
		}

		public static string GetPenglitThumbnailName()
		{
			return "thumbnail/penlight";
		}

		public static string GetVirtualLiveItemThumbnailName()
		{
			return "thumbnail/virtual_live_item";
		}

		public static string GetCommonEventThumbnailName(string bundleName)
		{
			return $"thumbnail/common_event/{bundleName}";
		}

		public static string GetStoryChapterImageName(string bundleName)
		{
			return $"story/chapter_image/{bundleName}";
		}

		public static string GetStoryEpisodeImageName(string bundleName)
		{
			return $"story/episode_image/{bundleName}";
		}

		public static string GetStoryBackgroundName(string bundleName)
		{
			return $"story/background/{bundleName}";
		}

		public static string GetStoryTitleImageName(string bundleName)
		{
			return $"story/title_image/{bundleName}";
		}

		public static string GetUnitStoryScenarioBundleName(string bundleName)
		{
			return $"scenario/unitstory/{bundleName}";
		}

		public static string GetUnitStoryVoiceBundleName(string bundleName)
		{
			return $"sound/scenario/voice/{bundleName}";
		}

		public static string GetEventStoryVoiceBundleName(string bundleName)
		{
			return $"sound/scenario/voice/{bundleName}";
		}

		public static string GetTutorialStoryVoiceBundleName(string bundleName)
		{
			return $"sound/tutorial_scenario/voice/{bundleName}";
		}

		public static string GetSpecialStoryScenarioBundleName(string bundleName)
		{
			return $"scenario/special/{bundleName}";
		}

		public static string GetSpecialStoryVoiceBundleName(string bundleName)
		{
			return $"sound/scenario/voice/{bundleName}";
		}

		public static string GetCharacterScenarioDataBundleName()
		{
			return "character/scenario_data";
		}

		public static string GetCardStoryScenarioBundleName(string bundleName)
		{
			return $"character/member/{bundleName}";
		}

		public static string GetCardStoryVoiceBundleName(string bundleName)
		{
			return $"sound/card_scenario/voice/{bundleName}";
		}

		public static string GetSystemLive2DVoiceBundleName(string bundleName)
		{
			return $"sound/system_live2d/voice/{bundleName}";
		}

		public static string GetSystemVoiceBundleName(string bundleName)
		{
			return $"sound/system/voice/{bundleName}";
		}

		public static string GetGachaVoiceBundleName(string bundleName)
		{
			return $"sound/gacha/get_voice/{bundleName}";
		}

		public static string GetScenarioBackgroundName(string bundleName)
		{
			return $"scenario/background/{bundleName}";
		}

		public static string GetCharacterArchiveMysekaiTalkBgName(string bundleName)
		{
			return $"character_archive/mysekai_talk/{bundleName}";
		}

		public static string GetScenarioMovieName(string bundleName)
		{
			return $"scenario/movie/{bundleName}";
		}

		public static string GetScenarioEffectName(string bundleName)
		{
			return $"scenario/effect/{bundleName}";
		}

		public static string GetScenarioSEName(string bundleName)
		{
			return $"sound/scenario/se/{bundleName}";
		}

		public static string GetWorldMapBackgroundName(string bundleName)
		{
			return $"worldmap/background/{bundleName}";
		}

		public static string GetWorldMapContentName(string bundleName)
		{
			return $"worldmap/contents/{bundleName}";
		}

		public static string GetWorldMapRealWorldOverlayObjectName(string bundleName)
		{
			return $"worldmap/real_overlay_object/{bundleName}";
		}

		public static string GetWorldMapAssetBundleLabel()
		{
			MasterSpecialSeason currentSpecialSeason = SpecialSeasonUtility.GetCurrentSpecialSeason();
			if (currentSpecialSeason != null)
			{
				return currentSpecialSeason.specialSeasonType.ToString().ToLower();
			}
			return "normal";
		}

		public static string GetHomeBannerName(string bundleName)
		{
			return $"home/banner/{bundleName}";
		}

		public static string GetTutorialImageName(string bundleName)
		{
			return $"tutorial/{bundleName}";
		}

		public static string GetGachaScreenName(string bundleName)
		{
			return $"gacha/{bundleName}/screen";
		}

		public static string GetGachaLogoName(string gachaBundleName)
		{
			return $"gacha/{gachaBundleName}/logo";
		}

		public static string GetCollectionGachaLogoName(string gachaBundleName)
		{
			return $"gacha/collection/logo/{gachaBundleName}";
		}

		public static string GetGachaGaugeResourceName(string bundleName)
		{
			return $"gacha/gacha_gauge/{bundleName}";
		}

		public static string GetShaderGroupName(string bundleName)
		{
			return $"shader/{bundleName}";
		}

		public static string GetLiveMusicName(string bundleName)
		{
			return $"music/long/{bundleName}";
		}

		public static string GetVirtualLiveMCName(string bundleName)
		{
			string text = $"virtual_live/mc/{bundleName}";
			if (global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.ExistsBundleFile(text))
			{
				return text;
			}
			return string.Format("virtual_live/mc/{0}", "0001_01");
		}

		public static string GetLiveNoteSeAssetPathName(string bundleName)
		{
			return "live/tap_se/" + bundleName;
		}

		public static string GetLiveMusicScoreName(string bundleName)
		{
			return $"music/music_score/{bundleName}";
		}

		public static string GetLiveTimelinelName(int musicId, string bundleName, bool isConvertNotExistFileToDefaultFile = true)
		{
			string text = string.Format("live_pv/timeline/{0}/{1}", ((int)musicId).ToString("0000"), bundleName);
			if (isConvertNotExistFileToDefaultFile)
			{
				if (global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.ExistsBundleFile(text))
				{
					return text;
				}
				text = string.Format("live_pv/timeline/{0}/{1}", "0001", bundleName);
			}
			return text;
		}

		public static string GetVirtualLiveTimelinelName(int musicId, string bundleName)
		{
			return string.Format("live_pv/virtual_live/timeline/{0}/{1}", ((int)musicId).ToString("0000"), bundleName);
		}

		public static string GetLiveStageModelName(string bundleName)
		{
			string text = $"live_pv/model/stage/{bundleName}";
			if (global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.ExistsBundleFile(text))
			{
				return text;
			}
			return string.Format("live_pv/model/stage/{0}", "0001");
		}

		public static string GetLiveStageOverrideTextureName(int id, bool isCutIn = false)
		{
			return string.Format("live_pv/model/stage_override_texture/{0}", ((int)id).ToString((!isCutIn) ? "0000" : "D6"));
		}

		public static string GetLiveStageDecorationModelName(int id, bool isCutIn = false)
		{
			return string.Format("live_pv/model/stage_decoration/{0}", ((int)id).ToString((!isCutIn) ? "0000" : "D6"));
		}

		public static string GetLivePenlightModelName(int id)
		{
			return string.Format("live_pv/model/penlight/{0}", ((int)id).ToString("0000"));
		}

		public static string GetLiveCameraDecorationModelName(int id, bool isCutIn = false)
		{
			return string.Format("live_pv/model/camera_decoration/{0}", ((int)id).ToString((!isCutIn) ? "D4" : "D6"));
		}

		public static string GetLiveCharacterFaceModelName(string bundleName, HeadCostume3dAssetbundleType headCostume3dAssetbundleType = HeadCostume3dAssetbundleType.none)
		{
			string text = $"live_pv/model/character/face/{bundleName}";
			string text2 = text.Replace("character", "characterv2");
			if (IsSpecialHeadAsset(bundleName, headCostume3dAssetbundleType))
			{
				string text3 = "_" + headCostume3dAssetbundleType;
				text += text3;
				text2 += text3;
			}
			if (!global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.ExistsBundleFile(text2))
			{
				if (!global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.ExistsBundleFile(text))
				{
					bool flag = text.EndsWith("0000");
					text = text.Replace("0000", "0001");
					text2 = text2.Replace("0000", "0001");
					if (global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.ExistsBundleFile(text2))
					{
						return text2;
					}
					if (global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.ExistsBundleFile(text))
					{
						text2 = text;
					}
					else
					{
						object[] array = new object[1];
						if (text != null)
						{
							array[0] = text;
							global::CP.LogUtility.LogError("β1暫定対応 それでもなかったらミクに変換. {0}", array);
							text2 = string.Format("live_pv/model/character/face/{0}", "21/0001");
						}
						else
						{
							array[0] = text;
							global::CP.LogUtility.LogError("β1暫定対応 それでもなかったらミクに変換. {0}", array);
							text2 = string.Format("live_pv/model/character/face/{0}", "21/0001");
						}
					}
				}
				else
				{
					text2 = text;
				}
			}
			return text2;
		}

		private static bool IsSpecialHeadAsset(string bundleName, HeadCostume3dAssetbundleType headCostume3dAssetbundleType)
		{
			int num;
			long num2;
			if (!bundleName.Contains("0000"))
			{
				if (!bundleName.Contains("0001"))
				{
					return false;
				}
				num = 0;
				num2 = 0L;
			}
			else
			{
				num = 0;
				num2 = 0L;
			}
			int num3;
			while (true)
			{
				num3 = specialHeadAssetTypes.Length;
				if (num >= num3)
				{
					return num < num3;
				}
				if (specialHeadAssetTypes[(nint)num2] == headCostume3dAssetbundleType)
				{
					break;
				}
				num2 = (uint)(num + 1);
				num++;
			}
			return num < num3;
		}

		public static string GetLiveCharacterBodyModelName(MasterGameCharacter character, string bundleName)
		{
			bool flag = character.breastSize.Equals("none");
			string text = character.figure;
			if (!flag)
			{
				text = text + "_" + character.breastSize;
			}
			string text2 = $"live_pv/model/character/body/{bundleName}/{text}";
			string text3 = text2.Replace("character", "characterv2");
			if (!global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.ExistsBundleFile(text2))
			{
				if (!global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.ExistsBundleFile(text3))
				{
					global::CP.LogUtility.LogError("β2暫定対応 対象のBodyモデルが存在しない場合共通衣装に変換:{0}", text2);
					text2 = string.Format("live_pv/model/character/body/{0}/{1}", (!character.IsFigureMan) ? "99/0001" : "99/0002", text);
					text3 = ((!global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.ExistsBundleFile(text3)) ? text2 : text3);
				}
			}
			else
			{
				text3 = ((!global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.ExistsBundleFile(text3)) ? text2 : text3);
			}
			return text3;
		}

		public static string GetLiveCharacterColorTextureName(MasterGameCharacter character, string bodyBundleName, string bundleName)
		{
			bool flag = character.breastSize.Equals("none");
			string text = character.figure;
			if (!flag)
			{
				text = text + "_" + character.breastSize;
			}
			string text2 = $"live_pv/model/character/color_variation/body/{bodyBundleName}/{text}/{bundleName}";
			string text3 = text2.Replace("character", "characterv2");
			if (!global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.ExistsBundleFile(text2))
			{
				if (!global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.ExistsBundleFile(text3))
				{
					global::CP.LogUtility.LogError("カラーバリエーションが存在しないためデフォカラーに変換" + text2);
					text2 = string.Empty;
					text3 = ((!global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.ExistsBundleFile(text3)) ? text2 : text3);
				}
			}
			else
			{
				text3 = ((!global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.ExistsBundleFile(text3)) ? text2 : text3);
			}
			return text3;
		}

		public static string GetLiveHeadOptionalModelName(string bundleName)
		{
			string text = $"live_pv/model/character/head_optional/{bundleName}";
			string text2 = text.Replace("character", "characterv2");
			if (!global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.ExistsBundleFile(text))
			{
				if (!global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.ExistsBundleFile(text2))
				{
					global::CP.LogUtility.LogError("アクセサリモデルが存在しない : " + text);
					text = string.Empty;
					text2 = ((!global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.ExistsBundleFile(text2)) ? text : text2);
				}
			}
			else
			{
				text2 = ((!global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.ExistsBundleFile(text2)) ? text : text2);
			}
			return text2;
		}

		public static string GetLiveHeadOptionalColorTextureName(string oprionalBundleName, string bundleName)
		{
			string text = $"live_pv/model/character/color_variation/head_optional/{oprionalBundleName}/{bundleName}";
			string text2 = text.Replace("character", "characterv2");
			if (!global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.ExistsBundleFile(text))
			{
				if (!global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.ExistsBundleFile(text2))
				{
					global::CP.LogUtility.LogError("アクセサリカラバリが存在しない : " + text);
					text = string.Empty;
					text2 = ((!global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.ExistsBundleFile(text2)) ? text : text2);
				}
			}
			else
			{
				text2 = ((!global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.ExistsBundleFile(text2)) ? text : text2);
			}
			return text2;
		}

		public static string GetLiveCharacterWaterEyePresetTableName()
		{
			if (global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.ExistsBundleFile("live_pv/model/character_settings/water_eye_preset"))
			{
				return "live_pv/model/character_settings/water_eye_preset";
			}
			global::CP.LogUtility.LogError("瞳うるうるプリセットが存在しません." + "live_pv/model/character_settings/water_eye_preset");
			return string.Empty;
		}

		public static string GetLiveMeshFlareParaTexDataFolderPath(int mvId)
		{
			int num = mvId;
			string text = string.Format("live_pv/model/mesh_flare_para/textures/{0}", num.ToString("0000"));
			if (!global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.ExistsBundleFile(text))
			{
				global::CP.LogUtility.LogError($"楽曲ID{num}に対応するMeshFlareParaのテクスチャ参照アセットが存在しません.");
				text = string.Empty;
			}
			return text;
		}

		public static string GetLiveMeshFlareParaControllerFolderPath()
		{
			string text = $"live_pv/model/mesh_flare_para/common";
			if (!global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.ExistsBundleFile(text))
			{
				global::CP.LogUtility.LogError("MeshFlarePara Controllerが存在しません.");
				text = string.Empty;
			}
			return text;
		}

		public static string GetLiveSekaiLensFlareMegaPresetsPath()
		{
			if (global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.ExistsBundleFile("live_pv/model/sekai_lens_flare/presets/mega_presets/mega_atlas"))
			{
				return "live_pv/model/sekai_lens_flare/presets/mega_presets/mega_atlas";
			}
			global::CP.LogUtility.LogError("SekaiLensFlare MegaPresetsが存在しません.");
			return string.Empty;
		}

		public static string GetLiveHeightFogPath(int id, bool isCutIn = false)
		{
			string text = string.Format("live_pv/model/height_fog/{0}", ((int)id).ToString((!isCutIn) ? "D4" : "D6"));
			if (!global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.ExistsBundleFile(text))
			{
				global::CP.LogUtility.LogError("HeightFog用AssetBundleNameが存在しません. AssetBundleName: " + text);
				text = string.Empty;
			}
			return text;
		}

		public static string GetLiveMusicItemModelName(string bundleName)
		{
			string text = $"live_pv/model/music_item/{bundleName}";
			if (!global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.ExistsBundleFile(text))
			{
				text = string.Empty;
			}
			return text;
		}

		public static string GetStreamingLiveMusicItemModelNameRaw(string bundleName)
		{
			return $"streaming_live/model/music_item/{bundleName}";
		}

		public static string GetStreamingLiveMusicItemModelName(string bundleName)
		{
			string text = GetStreamingLiveMusicItemModelNameRaw(bundleName);
			if (!global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.ExistsBundleFile(text))
			{
				text = string.Empty;
			}
			return text;
		}

		public static string GetCardAssetBundleName(string bundleName, bool isTraining)
		{
			return bundleName + ((!isTraining) ? "_normal" : "_after_training");
		}

		public static string GetHonorBundleName(string bundleName)
		{
			return $"honor/{bundleName}";
		}

		public static string GetHonorFrameBundleName(string bundleName)
		{
			return $"honor_frame/{bundleName}";
		}

		public static string GetRankLiveHonorBundleName(string bundleName)
		{
			return $"rank_live/honor/{bundleName}";
		}

		public static string GetBondsHonorWordAssetBundleName(string assetBundleName)
		{
			return $"bonds_honor/word/{assetBundleName}";
		}

		public static string GetCharacterIconAssetBundleName(string assetBundleName)
		{
			return $"bonds_honor/character/{assetBundleName}";
		}

		public static string GetBondsHonorWordAssetBundleName(string assetBundleName, int rarity)
		{
			return string.Format("bonds_honor/word/{0}_{1}", assetBundleName, ((int)rarity).ToString("00"));
		}

		public static string GetHonorBackgroundAssetBundleName(string assetBundleName)
		{
			return $"honor_background/{assetBundleName}";
		}

		public static string GetHonorWordAssetBundleName(string assetBundleName, int rarity)
		{
			return string.Format("honor_word/{0}_{1}", assetBundleName, ((int)rarity).ToString("00"));
		}

		public static string GetHonorWordAssetBundleName(string fileName)
		{
			return $"honor_word/{fileName}";
		}

		public static string GetHonorMedalAssetBundleName()
		{
			return "honor_medal/medal";
		}

		public static string GetMainHonorThumbnailFileName(int rarity)
		{
			return $"main{rarity}";
		}

		public static string GetSubHonorThumbnailFileName(int rarity)
		{
			return $"sub{rarity}";
		}

		public static string GetCharacterHorizontalLabelFileName(int characterId)
		{
			return $"chr_name_h_{characterId}";
		}

		public static string GetCharacterVerticalLabelFileName(int characterId)
		{
			return $"chr_v_lb_{characterId}";
		}

		public static string GetCharacterHorizontalLabelFileNameByCharacterId(int characterId)
		{
			return $"chr_h_lb_{characterId}";
		}

		public static string GetStampBalloonBundleName()
		{
			return "stamp_balloon";
		}

		public static string GetStampBalloonFineName(int balloonId)
		{
			return $"balloon_stamp_{balloonId:D2}";
		}

		public static string GetStampBundleName(string bundleName)
		{
			return $"stamp/{bundleName}";
		}

		public static string GetStampDummyBundleName(string bundleName)
		{
			string text = $"stamp/{bundleName}";
			if (global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.ExistsBundleFile(text))
			{
				return text;
			}
			return string.Format("stamp/{0}", "dummy");
		}

		public static string GetMultiRoomBundleName(string bundleName)
		{
			string text = $"multi_room/{bundleName}";
			if (global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.ExistsBundleFile(text))
			{
				return text;
			}
			return string.Format("multi_room/{0}", "room1");
		}

		public static string GetMusicVideoDataBundleName(int musicId, bool isCutIn = false)
		{
			return string.Format("live_pv/mv_data/{0}", ((int)musicId).ToString((!isCutIn) ? "0000" : "D6"));
		}

		public static string GetMusicVideo2DModeDataBundleName(int musicId)
		{
			return $"live_pv/2dmode/boot/{musicId:0000}";
		}

		public static string GetMemberCardDefaultImageName(string defaultImage)
		{
			return (!(defaultImage == "special_training")) ? "normal" : "after_training";
		}

		public static string GetMemberTrmCardAssetBundleName(string bundleName)
		{
			return $"character/member_cutout_trm/{bundleName}";
		}

		public static string GetMemberGachaCardAssetBundleName(string bundleName)
		{
			return $"character/member_gacha/{bundleName}";
		}

		public static string GetLive2dModeBackGroundAssetBundleName(string bundleName)
		{
			string text = $"live/2dmode/background/{bundleName}";
			if (global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.ExistsDownloadedBundleFile(text))
			{
				return text;
			}
			return string.Format("live/2dmode/background/{0}", "default");
		}

		public static string GetResourceBoxThumbnailName()
		{
			return "thumbnail/resource_box";
		}

		public static string GetGachaEffectAssetBundlelName()
		{
			return "effect_asset/gacha";
		}

		public static string GetCharacterLabelAssetBundlelName()
		{
			return "character/label";
		}

		public static string GetCharacterLabelVerticalAssetBundlelName()
		{
			return "character/label_vertical";
		}

		public static string GetCharacterLabelHorizontalAssetBundleName()
		{
			return "character/label_horizontal";
		}

		public static string GetCharacterNameAlphabetAssetBundleName()
		{
			return "character/name_alphabet";
		}

		public static string GetCharacterNameAlphabetFileName(int characterId)
		{
			return $"chr_name_line_{characterId}";
		}

		public static string GetCharacterFullNameLineAssetBundleName()
		{
			return "character/full_name_line";
		}

		public static string GetCharacterFullNameLineFileName(int characterId)
		{
			return $"chr_name_full_line_{characterId}";
		}

		public static string GetCharacterTrimAssetBundlelName()
		{
			return "character/trim";
		}

		public static string GetCharacterCardFrameNameAssetBundleName()
		{
			return "character/cardframe_name";
		}

		public static string GetCharacterCardFrameNameFileName(int characterId)
		{
			return $"cardFrame_name_{characterId}";
		}

		public static string GetUnitBackgroundAssetBundleName()
		{
			return "unit_background";
		}

		public static string GetUnitBackgroundFileName(UnitType unitType)
		{
			if (unitType == UnitType.piapro)
			{
				return string.Format("bg_{0}", "virtual_singer");
			}
			return $"bg_{unitType.ToString()}";
		}

		public static string GetMovieAssetBundleName(string bundleName, global::Sekai.Movie.MovieType type)
		{
			if (type != global::Sekai.Movie.MovieType.Gacha)
			{
				return (type != global::Sekai.Movie.MovieType.Free) ? "" : bundleName;
			}
			return "movie/gacha/" + bundleName;
		}

		public static string GetTutorialMovieName(string bundleName)
		{
			return $"tutorial/movie/{bundleName}";
		}

		public static string GetTutorialSlideName(string bundleName)
		{
			return $"tutorial/slide/{bundleName}";
		}

		public static string GetEffectLessonBundleName()
		{
			return "effect_asset/lesson/default";
		}

		public static string GetCharacterRankExpThumbnailName()
		{
			return "thumbnail/character_rank_exp";
		}

		public static string GetProfileStoryScenarioBundleName()
		{
			return "scenario/profile";
		}

		public static string GetProfileStoryVoiceBundleName(string bundleName)
		{
			return $"sound/scenario/voice/{bundleName}";
		}

		public static string GetScenarioPartVoiceBundleName(string bundleName)
		{
			return $"sound/scenario/part_voice/{bundleName}";
		}

		public static string GetScenarioStartAppPartVoiceBundleName(string bundleName)
		{
			return $"sound/scenario/voice/{bundleName}";
		}

		public static string GetPartVoiceAssetName(string assetName, string unit)
		{
			return $"part_voice_{assetName}_{unit}";
		}

		public static string GetSubCharacterPartVoiceAssetName(string assetName)
		{
			return $"part_voice_{assetName}";
		}

		public static string GetBoostItemBundleName()
		{
			return "thumbnail/boost_item";
		}

		public static string GetBoostPresentBundleName()
		{
			return "thumbnail/boost_present";
		}

		public static string GetVirtualLiveMcExtensionBundleName(string bundleName)
		{
			return "virtual_live/mc_extension/" + bundleName;
		}

		public static string GetVirtualLiveAddonSettingsBundleName(int musicId, string bundleName)
		{
			return string.Format("virtual_live/virtual_live_addon_settings/{0}/{1}", ((int)musicId).ToString("0000"), bundleName);
		}

		public static string GetVirtualLiveMusicExtensionModelBundleName(string bundleName)
		{
			return $"virtual_live/live/music_extension_model/{bundleName}";
		}

		public static string GetVirtualLiveLobbyBundleName(string bundleName)
		{
			return "virtual_live/lobby/" + bundleName;
		}

		public static string GetSuperVirtualLiveLobbyBundleName(string bundleName)
		{
			return "virtual_live/svl_lobby/" + bundleName;
		}

		public static string GetStreamingLiveLobbyCutsceneBundleName(string streamingLiveDataName, string bundleName)
		{
			return "streaming_live/lobby/cutscene/" + streamingLiveDataName + "/" + bundleName;
		}

		public static string GetVirtualLiveCheerMessageFormBundleName()
		{
			return "virtual_live/message/form";
		}

		public static string GetVirtualLiveCheerMessageBalloonBundleName()
		{
			return "virtual_live/message/balloon";
		}

		public static string GetVirtualLiveAvatarBundleName(string bundleName)
		{
			return "virtual_live/avatar/model/" + bundleName;
		}

		public static string GetVirtualLiveAvatarDecorationBundleName(string bundleName)
		{
			return "virtual_live/avatar/decoration/" + bundleName;
		}

		public static string GetVirtualLiveAvatarSkinBundleName(string bundleName)
		{
			return "virtual_live/avatar/skin/" + bundleName;
		}

		public static string GetVirtualLiveAvatarMotionBundleName()
		{
			return "virtual_live/avatar/motion";
		}

		public static string GetVirtualLivePenlightBundleName(string bundleName)
		{
			return "virtual_live/avatar/penlight/" + bundleName;
		}

		public static string GetVirtualLiveItemBundleName(string bundleName)
		{
			return "virtual_live/item/" + bundleName;
		}

		public static string GetVirtualLiveOverrideCostIconBundleName(string bundleName)
		{
			return "virtual_live/override_cost/icon/" + bundleName;
		}

		public static string GetVirtualLivePerformerMotionBundleName(string bundleName)
		{
			return "virtual_live/performer/motion/" + bundleName;
		}

		public static string GetVirtualLivePerformerBreathBundleName(string bundleName)
		{
			return "virtual_live/performer/breath/" + bundleName;
		}

		public static string GetVirtualLivePerformanceDataBundleName(string bundleName)
		{
			return "virtual_live/live/performance_data/" + bundleName;
		}

		public static string GetVirtualLiveStageSettingsBundleName(string bundleName)
		{
			return "virtual_live/stage_settings/" + bundleName;
		}

		public static string GetVirtualLivePerformerFacialBundleName(string bundleName)
		{
			return "virtual_live/performer/facial/" + bundleName;
		}

		public static string GetVirtualLivePerformerFacialAnimationName(string bundleName)
		{
			return "virtual_live/performer/facial/" + bundleName + "/" + bundleName;
		}

		public static string GetVirtualLivePerformerSeBundleName(string bundleName)
		{
			return "virtual_live/mc/se/" + bundleName;
		}

		public static string GetVirtualLivePerformerVoiceBundleName(string bundleName)
		{
			return "virtual_live/mc/voice/" + bundleName;
		}

		public static string GetModel3DMotionBundleName(MasterGameCharacterUnit character, Model3dMotionType motionType)
		{
			string text;
			switch (motionType)
			{
			case Model3dMotionType.Costume:
			{
				global::Sekai.MasterDataManager master = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance;
				MasterGameCharacterUnit masterGameCharacterUnit = master.GetMasterGameCharacterUnit(character.gameCharacterId, character.UnitType);
				// ReSekai: the master data has costume motions for units 1-31 only, none for Rin, Len, Luka, MEIKO and KAITO inside
				// a group (units 32-56). The game's lookup came back null there, and the NullReferenceException left the costume
				// screen's model in its bind pose (T-pose). Such a unit takes the motion of the character's own unit (piapro for
				// the virtual singers), else the generic one the Preview type uses.
				if (masterGameCharacterUnit == null || !master.HasMasterGameCharacterUnit3DMotion(masterGameCharacterUnit.id, CharacterMotionType.costume_setting))
				{
					MasterGameCharacter own = master.GetMasterGameCharacter(character.gameCharacterId);
					masterGameCharacterUnit = own == null ? null : master.GetMasterGameCharacterUnit(own.id, own.UnitType);
					if (masterGameCharacterUnit == null || !master.HasMasterGameCharacterUnit3DMotion(masterGameCharacterUnit.id, CharacterMotionType.costume_setting))
					{
						goto case Model3dMotionType.Preview;
					}
				}
				text = "character/motion/costume_setting/" + master.GetRandomMasterGameCharacterUnit3DMotion(masterGameCharacterUnit.id, CharacterMotionType.costume_setting).assetbundleName;
				break;
			}
			default:
				text = $"model3d/motion/result/{character.id:00}";
				break;
			case Model3dMotionType.Preview:
			{
				MasterGameCharacter masterGameCharacter = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacter(character.gameCharacterId);
				text = "character/motion/costume_setting/" + ((masterGameCharacter.figure == "ladies") ? "ladies" : ((!(masterGameCharacter.figure == "girls")) ? "mens" : "ladies"));
				break;
			}
			}
			return (!global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.ExistsBundleFile(text)) ? "model3d/motion/result/01" : text;
		}

		public static string GetVirtualLivePerformerScenarioBundleName(string bundleName)
		{
			return "virtual_live/mc/scenario/" + bundleName;
		}

		public static string GetVirtualLivePerformerTimelineBundleName(string bundleName)
		{
			return "virtual_live/mc/timeline/" + bundleName;
		}

		public static string GetVirtualLivePerformerBGMBundleName(string bundleName)
		{
			return "virtual_live/mc/bgm/" + bundleName;
		}

		public static string GetLiveSEBundleName(string bundleName)
		{
			return "live/sound/live_se/" + bundleName;
		}

		public static string GetVirtualLivePerformerEffectBundleName(string bundleName)
		{
			return "virtual_live/effect/" + bundleName;
		}

		public static string GetLiveCutinVoiceAssetBundleName(string bundleName)
		{
			string text = "live/voice/cutin/" + bundleName;
			return (!global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.ExistsBundleFile(text)) ? "live/voice/cutin/dummy_cutin" : text;
		}

		public static string Get2DModeSekaiMVAssetBundleName(string bundleName)
		{
			return "live/2dmode/sekai_mv/" + bundleName;
		}

		public static string Get2DModeSekaiMVAssetBundleNameByMusicData(LiveMusicData musicData)
		{
			return Get2DModeSekaiMVAssetBundleName(variant: MusicUtility.ResolveMv2dVariant(musicVocalId: musicData.Vocal?.id ?? 0, musicId: musicData.Music.id), musicId: musicData.Music.id);
		}

		public static string Get2DModeSekaiMVAssetBundleName(int musicId, MasterMusicAssetVariant variant)
		{
			return Get2DModeSekaiMVAssetBundleName((variant == null) ? ((int)musicId).ToString("0000") : variant.assetbundleName);
		}

		public static string Get2DModeOriginalMVAssetBundleName(string bundleName)
		{
			return "live/2dmode/original_mv/" + bundleName;
		}

		public static string Get2DModeImageAssetBundleName(string bundleName)
		{
			return "live/2dmode/image/" + bundleName;
		}

		public static string GetCrystalShopThumbnailAssetBundleName(string bundleName)
		{
			return "crystal_shop/thumbnail/" + bundleName;
		}

		public static string GetModel3DCommonMotionBundleName(string bundleName)
		{
			return "model3d/motion/common/" + bundleName;
		}

		public static string GetVirtualLiveEffectBundleName(string bundleName)
		{
			return "virtual_live/live/effect/" + bundleName;
		}

		public static string GetVirtualLiveStageAnimationBundleName(string bundleName)
		{
			return "virtual_live/live/stage_animation/" + bundleName;
		}

		public static string GetMenuBGMName(string bundleName)
		{
			return $"sound/menu/menu_bgm/{bundleName}";
		}

		public static string GetCheerfulCarnivalBGMName(string bundleName)
		{
			return $"sound/cheerful_carnival/bgm/{bundleName}";
		}

		public static string GetLobbyBGMName(string bundleName)
		{
			return $"sound/virtual_live/lobby_bgm/{bundleName}";
		}

		public static string GetVirtualLiveExtensionModelBundleName(string bundleName)
		{
			return "virtual_live/live/stage_performance/" + bundleName;
		}

		public static string GetVirtualLiveExtensionModelAnimationBundleName(string bundleName)
		{
			return "virtual_live/live/stage_performance_animation/" + bundleName;
		}

		public static string GetVirtualLiveBannerBundleName(string bundleName)
		{
			return "virtual_live/select/banner/" + bundleName;
		}

		public static string GetVirtualLiveEventTeamFlagBundleName(string bundleName)
		{
			return "virtual_live/event_team/flag/" + bundleName;
		}

		public static string GetVirtualLiveEventWinObjectBundleName(string bundleName)
		{
			return "virtual_live/event_team/win_object/" + bundleName;
		}

		public static string GetStageObjectBundleName(string bundleName)
		{
			return "model3d/model/stage_object/" + bundleName;
		}

		public static string GetVirtualLiveSEBundleName(string bundleName)
		{
			return "virtual_live/sound/se/" + bundleName;
		}

		public static string GetUnitStoryScreenImageName(string bundleName)
		{
			return $"unit_story/{bundleName}/screen_image";
		}

		public static string GetUnitStoryBGMAssetBundleName(string bundleName)
		{
			return $"unit_story/{bundleName}/bgm";
		}

		public static string GetUnitStoryBGMName(MasterUnitStoryEpisodeGroup unitStoryEpisodeGroup)
		{
			if (unitStoryEpisodeGroup.UnitType == UnitType.piapro)
			{
				
			}
			return GetUnitStoryBGMName(unitStoryEpisodeGroup.UnitType);
		}

		public static string GetUnitStoryBGMName(UnitType unitType)
		{
			if ((uint)(unitType + -2) <= 4u)
			{
				return unitType switch
				{
					UnitType.theme_park => "BGM_STORY_WONDERLANDS", 
					UnitType.idol => "BGM_STORY_MOREMORE", 
					UnitType.street => "BGM_STORY_VIVIDBAD", 
					UnitType.light_sound => "BGM_STORY_LEONEED", 
					_ => "BGM_STORY_NIGHTCODE", 
				};
			}
			return "";
		}

		

		public static string GetEventStoryScreenImageName(string bundleName)
		{
			return $"event_story/{bundleName}/screen_image";
		}

		public static string GetEventStoryEpisodeImageName(string bundleName)
		{
			return $"event_story/{bundleName}/episode_image";
		}

		public static string GetEventStoryScenarioName(string bundleName)
		{
			return $"event_story/{bundleName}/scenario";
		}

		public static string GetEventStoryScenarioSeName(string scenarioBundleName)
		{
			return string.Format("{0}{1}", scenarioBundleName, "_se");
		}

		public static string GetEventLogoBundleName(string bundleName)
		{
			return $"event/{bundleName}/logo";
		}

		public static string GetEventScreenBundleName(string bundleName)
		{
			return $"event/{bundleName}/screen";
		}

		public static string GetEventIconBundleName(string bundleName)
		{
			return $"event/{bundleName}/icon";
		}

		public static string GetEventPopBundleName(string bundleName)
		{
			return $"event/{bundleName}/pop";
		}

		public static string GetEventSlideBundleName(string bundleName)
		{
			return $"event/{bundleName}/slide";
		}

		public static string GetEventBGMBundleName(string bundleName)
		{
			return $"event/{bundleName}/bgm";
		}

		public static string GetCheerfulEventTeamImageBundleName(string bundleName)
		{
			return $"event/{bundleName}/team_image";
		}

		public static string GetEventLoginBonusBundleName(string bundleName)
		{
			return $"loginbonus/event/{bundleName}";
		}

		public static string GetLoginBonusAdditionalAsset(string bundleName, string type)
		{
			return $"loginbonus/additional_asset/{bundleName}/{type}";
		}

		public static string GetGachaSEBundleName(string bundleName)
		{
			return $"gacha/sound/se/{bundleName}";
		}

		public static string GetStreamingLiveStageModelName(string bundleName)
		{
			return $"streaming_live/model/stage/{bundleName}";
		}

		public static string GetStreamingLiveStagePropModelName(string bundleName)
		{
			return $"streaming_live/model/stage_prop/{bundleName}";
		}

		public static string GetStreamingLiveStageeObjectModelName(string bundleName)
		{
			return $"streaming_live/model/stage_object/{bundleName}";
		}

		public static string GetStreamingLiveDataName(string bundleName)
		{
			return $"streaming_live/data/{bundleName}";
		}

		public static string GetStreamingLiveMusicName(string bundleName)
		{
			return $"streaming_live/music/{bundleName}";
		}

		public static string GetStreamingLiveSeName(string bundleName)
		{
			return $"streaming_live/se/{bundleName}";
		}

		public static string GetStreamingLiveLobbySeName(string bundleName)
		{
			return $"streaming_live/lobby/se/{bundleName}";
		}

		public static string GetStreamingLiveTimelineName(string bundleName)
		{
			return $"streaming_live/timeline/{bundleName}";
		}

		public static string GetStreamingLiveVideoName(string bundleName)
		{
			return $"streaming_live/video/{bundleName}";
		}

		public static string GetStreamingLiveShortTimelineName(string bundleName)
		{
			return $"streaming_live/short_timeline/{bundleName}";
		}

		public static string GetStreamingLiveArchiveName(string bundleName)
		{
			return $"streaming_live/archive/{bundleName}";
		}

		public static string GetAvatarName(string bundleName)
		{
			return $"streaming_live/mob_avatar/model/{bundleName}";
		}

		public static string GetMobAvatarMotionName(string bundleName)
		{
			return $"streaming_live/mob_avatar/motion/{bundleName}";
		}

		public static string GetCustomProfileCollectionName(string bundleName)
		{
			return $"custom_profile/collection/{bundleName}";
		}

		public static string GetCustomProfileCharacterIconName(string bundleName)
		{
			return $"custom_profile/character_icon/{bundleName}";
		}

		public static string GetCustomProfileUserInterfaceIconName(string bundleName)
		{
			return $"custom_profile/user_interface_icon/{bundleName}";
		}

		public static string GetCustomProfileMaterialName(string bundleName)
		{
			return $"custom_profile/material/{bundleName}";
		}

		public static string GetCustomProfileCollectionThumbnailName()
		{
			return "thumbnail/collection";
		}

		public static string GetCustomProfileCollectionGachaSpinAnimationName()
		{
			return "gacha/collection/animation";
		}

		public static string GetCustomProfileCollectionGachaTopName(string bundleName)
		{
			return $"gacha/collection/top/{bundleName}";
		}

		public static string GetCustomProfileCollectionGachaResaleName(string bundleName)
		{
			return $"gacha/collection/resale/{bundleName}";
		}

		public static string GetCustomProfileCollectionEma()
		{
			return "custom_profile/other/ema";
		}

		public static string GetCustomProfileCollectionAmulet()
		{
			return "custom_profile/other/amulet";
		}

		public static string GetCustomProfileFontName(string bundleName)
		{
			return string.Format("custom_profile/font", bundleName);
		}

		public static string GetVirtualLiveAvatarMapName(string bundleName)
		{
			return $"virtual_live/avatar_map/{bundleName}";
		}

		public static string GetVirtualLiveNavMeshName(string bundleName)
		{
			return $"virtual_live/nav_mesh/{bundleName}";
		}

		public static string GetStreamingLiveTicketName(string bundleName)
		{
			return $"streaming_live/live_ticket/{bundleName}";
		}

		public static string GetVirtualLivePamphletName(string bundleName)
		{
			return $"virtual_live/pamphlet/{bundleName}";
		}

		public static string GetStreamingLiveItemThumbnailName()
		{
			return "thumbnail/streaming_live";
		}

		public static string GetVirtualLivePamphletThumbnailName()
		{
			return "thumbnail/virtual_live_pamphlet";
		}

		public static string GetVirtualLiveBoothShopThumbnailName()
		{
			return "virtual_live_booth_shop/goods/thumbnail";
		}

		public static string GetRankLiveSeasonLogoName(string logoName)
		{
			return $"rank_live/logo/{logoName}";
		}

		public static string GetRankLiveGradeIconName(string gradeBundleName)
		{
			return $"rank_live/icon/{gradeBundleName}";
		}

		public static string GetRankLiveGradeBackgroundName(string seasonBundleName)
		{
			return $"rank_live/icon/{seasonBundleName}_grade_background";
		}

		public static string GetRankLiveTierIconName(string tierBundleName)
		{
			return $"rank_live/icon/{tierBundleName}";
		}

		public static string GetInGameVoiceFileName()
		{
			return "ingameVoice";
		}

		public static string GetMasterRankMatchGradeAssetBundleName(string assetBundleName)
		{
			return "rank_match/grade/" + assetBundleName;
		}

		public static string GetMasterRankMatchSeasonAssetBundleName(string assetBundleName)
		{
			return "rank_match/season/" + assetBundleName;
		}

		public static string GetLimitedTitleName(string bundleName)
		{
			return $"title_screen/{bundleName}";
		}

		public static string GetCharacterArchiveBGAreaSmallAssetBundleName()
		{
			return "character_archive/bg_area_small";
		}

		public static string GetCharacterArchiveBGAreaSmallFileName(int areaId)
		{
			return "bg_area_small_" + (int)areaId;
		}

		public static string GetCommonBGAreaAssetBundleName()
		{
			return "area/common_bg";
		}

		public static string GetCommonBGAreaAssetBundleName(int areaId)
		{
			return "bg_area_" + (int)areaId;
		}

		public static string GetStampMissionButtonIconBundleName()
		{
			return "stamp_mission_campaign_home_button_icons";
		}

		public static string GetStampMissionButtonIconPath(int stampMissionId)
		{
			return string.Format("{0}{1:00}", "stamp_mission_home_button_", stampMissionId);
		}

		public static string GetStampMissionCardCell()
		{
			return "prefab/stamp_card_cell";
		}

		public static string GetStampMissionSelectCardCell()
		{
			return "prefab/stamp_card_select_cell";
		}

		public static string GetStampMissionAssetName(MasterPanelMissionCampaign inSeassonData)
		{
			return "stamp_mission/" + inSeassonData.assetbundleName;
		}

		public static string GetStampMissionSoundAssetName(MasterPanelMissionCampaign inSeassonData)
		{
			return "stamp_mission/" + inSeassonData.bgmAssetbundleName;
		}

		public static string GetStampMissionStartAnimation()
		{
			return "prefab/fx_mission_start";
		}

		public static string GetStampMissionSheet(string assetBundleName)
		{
			return "prefab/sheet/" + assetBundleName;
		}

		public static string GetStampMissionSheetRewardIcon(string assetBundleName)
		{
			return "prefab/icon/" + assetBundleName;
		}

		public static string GetEventMissionCompleteIcon()
		{
			return "mission/event_mission/complete_icon";
		}

		public static string GetBeginnerMissionCompleteIcon()
		{
			return "mission/beginner_mission/complete_icon";
		}

		public static string GetExchangeHomeButtonIconBundleName()
		{
			return "exchange/home_button";
		}

		public static string GetPaidVirtualLiveThumbnail(string assetBundleName)
		{
			return $"paid_virtual_live/thumbnail/{assetBundleName}/icon";
		}

		public static string GetPaidVirtualLiveKeyVisual(string assetBundleName)
		{
			return $"paid_virtual_live/thumbnail/{assetBundleName}/key_visual";
		}

		public static string GetPaidVirtualLiveBackground(string assetBundleName)
		{
			return $"paid_virtual_live/bg/{assetBundleName}";
		}

		public static string GetCampaignPath()
		{
			return "campaign/{0}";
		}

		public static string GetFriendInvitationCampaignPath(MasterFriendInvitationCampaign master)
		{
			return $"campaign/{master.assetbundleName}";
		}

		public static string GetFriendInvitationCampaignContent()
		{
			return "prefab/friend_invitation_campaign_content";
		}

		public static string GetSoloTransitionEffectBundleName()
		{
			return "effect_asset/live/solo_transition";
		}

		public static string GetResultBackGroundFileName(int stageId)
		{
			return $"bg_result_{stageId}";
		}

		public static string GetResultBackGroundBundleName(int stageId)
		{
			return $"live/result/bg/bg_result_{stageId}";
		}

		public static string GetWaterCausticsProjectorBundleName()
		{
			return "live_pv/model/water_caustics";
		}

		public static global::System.Collections.Generic.IEnumerable<string> Get3DCutinBundleNames(global::Sekai.Core.MusicVideoData mvData)
		{
			int id = mvData.Id;
			global::System.Collections.Generic.HashSet<string> hashSet = new global::System.Collections.Generic.HashSet<string>();
			bool flag = hashSet.Add(GetMusicVideoDataBundleName(id, isCutIn: true));
			bool flag2 = hashSet.Add(GetLiveTimelinelName(id, "camera"));
			bool flag3 = hashSet.Add(GetLiveTimelinelName(id, "cutin"));
			bool flag4 = hashSet.Add(GetLiveTimelinelName(id, "character"));
			bool flag5 = hashSet.Add(GetLiveTimelinelName(id, "effect"));
			bool flag6 = hashSet.Add(GetLiveTimelinelName(id, "light"));
			bool flag7 = hashSet.Add(GetLiveTimelinelName(id, "penlight"));
			bool flag8 = hashSet.Add(GetLiveTimelinelName(id, "stage"));
			bool flag9 = hashSet.Add(GetLiveStageDecorationModelName(id, isCutIn: true));
			bool flag10 = hashSet.Add(GetLiveStageOverrideTextureName(id, isCutIn: true));
			bool flag11 = hashSet.Add(GetLivePenlightModelName(mvData.StageInfo.PenlightInfo.Id));
			if (mvData.CameraInfo.HasCameraDecoration)
			{
				bool flag12 = hashSet.Add(GetLiveCameraDecorationModelName(id, isCutIn: true));
			}
			if (mvData.StageInfo.EnableHeightFog)
			{
				bool flag13 = hashSet.Add(GetLiveHeightFogPath(id, isCutIn: true));
			}
			return hashSet;
		}

		public static string GetGroupAreaImageFileName(int areaId)
		{
			return $"area_image_{areaId}";
		}

		public static string GetGroupAreaImageBundleName(int areaId)
		{
			return $"area_image/area_image_{areaId}";
		}

		public static string GetAdRewardListThumbnailName()
		{
			return "thumbnail/ad_reward";
		}

		public static string GetAdRewardPresentThumbnailName()
		{
			return "thumbnail/ad_reward_present";
		}

		public static string GetWorldTreeAssetBundleName(string assetName)
		{
			return $"area_sd/{assetName}";
		}

		public static string GetWorldTreeEffectAssetBundleName(WorldTreeType type)
		{
			return $"area_sd/world_link_effect/{type.ToString().ToLower()}";
		}

		

		public static string GetSerialCodeItemThumbnailName()
		{
			return "thumbnail/serial_code_item";
		}

		public static string GetOutOfRingAreaTransitionAnimationBundleName(int areaId)
		{
			object[] array = new object[1];
			object obj = areaId;
			if (obj != null)
			{
				array[0] = obj;
				return global::CP.TextUtility.FormatText("worldmap/contents/collaboration/area{0}", array);
			}
			array[0] = obj;
			return global::CP.TextUtility.FormatText("worldmap/contents/collaboration/area{0}", array);
		}

		public static string GetUIPartsCharacterIconAssetBundleName(string assetBundleName)
		{
			return "character_icon/" + assetBundleName;
		}

		public static string GetMysekaiMissionPassAssetBundleName(string fileName)
		{
			object[] array = new object[1];
			if (fileName != null)
			{
				array[0] = fileName;
				return global::CP.TextUtility.FormatText("crystal_shop/thumbnail/{0}", array);
			}
			array[0] = fileName;
			return global::CP.TextUtility.FormatText("crystal_shop/thumbnail/{0}", array);
		}

		public static string GetVirtualLiveTransitionItemAssetBundleName()
		{
			return "thumbnail/virtual_live_transition_item";
		}

		public static string GetMusicCollaborationRhythmGameAssetBundleName(string assetBundleName)
		{
			return "music_collabo/rhythm_game/" + assetBundleName;
		}

		public static string GetMusicCollaborationOutGameAssetBundleName(string assetBundleName)
		{
			return "music_collabo/out_game/" + assetBundleName;
		}

		public static string GetOfficialMusicScoreAssetBundleName(string assetBundleName)
		{
			return "score_maker/custom_score/" + assetBundleName;
		}

		private static bool IsItemDirectory(string directoryName)
		{
			return ITEM_DIRECTORY_NAMES.Contains(directoryName);
		}

		private static bool IsModelDirectory(string directoryName)
		{
			return MODEL_DIRECTORY_NAMES.Contains(directoryName);
		}

		public static string GetCopySourceDirectory(string settingSourceDirectory, string parentDirectoryName)
		{
			return settingSourceDirectory + (IsItemDirectory(parentDirectoryName) ? "/01_model/02_item/" : (IsModelDirectory(parentDirectoryName) ? "/01_model/" : "/01_model/02_item/")) + parentDirectoryName;
		}

		public static string GetCharacterAssetBundleName(string asset)
		{
			return "mysekai/character/" + GetAssetBundleName(asset);
		}

		public static string GetCharacterMotionAssetBundleName()
		{
			return "mysekai/character_motion";
		}

		public static string GetFixtureAssetBundleName(string asset)
		{
			return "mysekai/fixture/" + GetAssetBundleName(asset);
		}

		public static string GetCustomFixtureAttachAssetBundleName(string asset)
		{
			return GetMysekaiCustomFixtureAttachName(GetAssetBundleName(asset));
		}

		public static string GetAcrylicStandTextureAssetBundleName(string asset)
		{
			return GetMysekaiAcrylicStandTextureAttachName(GetAssetBundleName(asset));
		}

		public static string GetEmoticonAssetBundleName(string asset)
		{
			return "mysekai/effect/emoticon/" + GetAssetBundleName(asset);
		}

		public static string GetBaseSiteAssetBundleName(string asset)
		{
			return "mysekai/site/base/" + GetAssetBundleName(asset);
		}

		public static string GetSiteObjectAssetBundleName(string asset)
		{
			return "mysekai/site/object/" + GetAssetBundleName(asset);
		}

		public static string GetToolAssetBundleName(string asset)
		{
			return "mysekai/tool/" + GetAssetBundleName(asset);
		}

		public static string GetScenarioAssetBundleName(string asset)
		{
			return "mysekai/talk/scenario/" + GetAssetBundleName(asset);
		}

		public static string GetTalkVoiceAssetBundleName(string asset)
		{
			return "mysekai/talk/voice/" + GetAssetBundleName(asset);
		}

		public static string GetThumbnailFixtureAssetBundle(string asset)
		{
			return "mysekai/thumbnail/fixture/" + GetAssetBundleName(asset);
		}

		public static string GetThumbnailMaterialAssetBundle(string asset)
		{
			return "mysekai/thumbnail/material/" + GetAssetBundleName(asset);
		}

		public static string GetThumbnailToolAssetBundle(string asset)
		{
			return "mysekai/thumbnail/tool/" + GetAssetBundleName(asset);
		}

		public static string GetThumbnailItemAssetBundle(string asset)
		{
			return "mysekai/thumbnail/item/" + GetAssetBundleName(asset);
		}

		public static string GetSEAssetBundle()
		{
			return "mysekai/sound/se/se_mysekai";
		}

		public static string GetFixtureSEAssetBundle(string asset)
		{
			string text = $"mysekai/sound/se/fixture/{GetAssetBundleName(asset)}";
			return (text != null) ? text : "";
		}

		public static string GetBgmAssetBundle(string asset)
		{
			return "mysekai/sound/bgm/" + GetAssetBundleName(asset);
		}

		public static string GetCommonEffectAssetBundle(string asset)
		{
			return "mysekai/effect/common/" + GetAssetBundleName(asset);
		}

		public static string GetFixtureAssetBundle(string asset)
		{
			return "mysekai/effect/fixture/" + GetAssetBundleName(asset);
		}

		public static string GetCutSceneAssetBundle(string asset)
		{
			return "mysekai/cut_scene/" + GetAssetBundleName(asset);
		}

		public static string GetFixtureCommonAnimationAssetBundleNAme(string category)
		{
			string text = $"mysekai/fixture_common_animation/{category}";
			return (text != null) ? text : "";
		}

		public static string GetSomeCharacterCommunicationAssetBundleName()
		{
			return "mysekai/some_character_communication";
		}

		public static string GetCharacterSettingAssetBundle()
		{
			return "mysekai/character_settings";
		}

		public static string GetEffectCommonMaterialAssetBundle(string asset)
		{
			return "mysekai/effect/common_material";
		}

		public static string GetAssetBundleName(string asset)
		{
			return global::System.IO.Path.GetFileNameWithoutExtension(asset).ToLower();
		}

		public static string GetCharacterCommonMotionAssetBundleName(string asset)
		{
			return "mysekai/player/motion/common";
		}

		public static string GetCharacterUniqueMotionAssetBundleName(string asset)
		{
			return "mysekai/player/motion/" + GetAssetBundleName(asset);
		}

		public static string GetMysekaiTalkName(string name)
		{
			return "mysekai/talk/scenario/" + name;
		}

		public static string GetMysekaiPlayerMotionName(string name)
		{
			return $"mysekai/player/motion/{name}";
		}

		public static string GetMysekaiPutFixtureEffect()
		{
			return "mysekai/effect/fixture/fx_fixture_put_01";
		}

		public static string GetMysekaiPutMarkerFixtureEffect(string effectName)
		{
			return "mysekai/effect/fixture/" + effectName;
		}

		public static string GetMysekaiEnvironmentName(int environmentId)
		{
			return $"mysekai/site/environment/{environmentId:D3}";
		}

		public static string GetMysekaiFieldCameraAssetBundleName()
		{
			return "mysekai/camera";
		}

		public static string GetMysekaiFieldCameraAssetName()
		{
			return "FieldCamera";
		}

		public static string GetMysekaiSiteRootObjectAssetBundleName()
		{
			return "mysekai/site/root";
		}

		public static string GetMysekaiSiteRootObjectAssetName()
		{
			return "SiteRoot";
		}

		public static string GetMysekaiMaterialThumbnail(string name)
		{
			return "mysekai/thumbnail/material/" + name;
		}

		public static string GetMysekaiFixtureThumbnail(string name)
		{
			return "mysekai/thumbnail/fixture/" + name;
		}

		public static string GetMysekaiFixturePlantThumbnail(string name, int fixtureId, int textureId)
		{
			object[] array = new object[4];
			string text;
			if ("mysekai/thumbnail/fixture/" != null)
			{
				if (!("mysekai/thumbnail/fixture/" is object))
				{
					throw new global::System.ArrayTypeMismatchException();
				}
				text = "mysekai/thumbnail/fixture/";
			}
			else
			{
				text = null;
			}
			array[0] = text;
			array[1] = name;
			array[2] = fixtureId;
			object obj2 = textureId;
			if (obj2 != null)
			{
				array[3] = obj2;
				return string.Format("{0}{1}_{2}_{3}", array);
			}
			array[3] = obj2;
			return string.Format("{0}{1}_{2}_{3}", array);
		}

		public static string GetMysekaiSurfaceAppearanceThumbnail(string name)
		{
			return "mysekai/thumbnail/surface_appearance/" + name;
		}

		public static string GetMysekaiMaterialPreview(string name)
		{
			return "mysekai/item_preview/material/" + name;
		}

		public static string GetMysekaiFixturePlantPreviewImage(string name, int fixtureId)
		{
			return string.Format("{0}{1}_{2}", "mysekai/item_preview/fixture/", name, fixtureId);
		}

		public static string GetMysekaiItemThumbnail(string name)
		{
			return "mysekai/thumbnail/item/" + name;
		}

		public static string GetMysekaiItemPreview(string name)
		{
			return "mysekai/item_preview/item/" + name;
		}

		public static string GetMysekaiToolPreview(string name)
		{
			return "mysekai/item_preview/tool/" + name;
		}

		public static string GetMysekaiToolThumbnail(string name)
		{
			return "mysekai/thumbnail/tool/" + name;
		}

		public static string GetMysekaiToolCircleThumbnail(string name)
		{
			return "mysekai/thumbnail/tool/" + name + "_c";
		}

		public static string GetMysekaiToolTransparentThumbnail(string name)
		{
			return "mysekai/thumbnail/tool/" + name + "_t";
		}

		public static string GetMysekaiToolTransparentThumbnailFileName(string name)
		{
			return name + "_t";
		}

		public static string GetMysekaiToolCircleThumbnailResourceName(string name)
		{
			return name + "_c";
		}

		public static string GetMysekaiPhenomenaThumbnail(string name)
		{
			return "mysekai/thumbnail/phenomena/" + name;
		}

		public static string GetMysekaiPlayerStatusThumbnail(string name)
		{
			return "mysekai/thumbnail/player_status/" + name;
		}

		public static string GetMysekaiPhotoFramePreview(string name)
		{
			return "mysekai/photo_frame/preview/" + name;
		}

		public static string GetMysekaiPhotoFrameThumbnail(string name)
		{
			return "mysekai/photo_frame/thumbnail/" + name;
		}

		public static string GetMysekaiPhotoEffectThumbnailName(string name)
		{
			return "mysekai/photo_effect/thumbnail/" + name;
		}

		public static string GetMysekaiMusicRecordSoundtrackJacketName(string name)
		{
			return "mysekai/music_record_soundtrack/jacket/" + name;
		}

		public static string GetMysekaiCustomFixtureAttachName(string name)
		{
			return "mysekai/custom_fixture_attach/" + name;
		}

		public static string GetMysekaiCategoryIconName(string name)
		{
			return "mysekai/icon/category_icon/" + name;
		}

		public static string GetMysekaiTabIconName(string name)
		{
			return "mysekai/icon/tab_icon/" + name;
		}

		public static string GetMysekaiSystemFixtureTypeName(string name)
		{
			return "mysekai/icon/system_icon/" + name;
		}

		public static string GetMysekaiActionIconName(string name)
		{
			return "mysekai/icon/action_icon/" + name;
		}

		public static string GetMysekaiAcrylicStandTextureAttachName(string name)
		{
			return "mysekai/acrylic_stand_texture/" + name;
		}

		public static string GetMysekaiGateThumbnailName(string name)
		{
			return "mysekai/thumbnail/gate/" + name;
		}

		public static string GetMysekaiGateLargeThumbnailName(string name)
		{
			return "mysekai/thumbnail/gate_large/" + name;
		}

		public static string GetMysekaiHomeObstacleAssetName(int siteLevel)
		{
			return $"rank{siteLevel}";
		}

		public static string GetMysekaiHouseAssetName(int level)
		{
			return $"mysekai/site/house/lv_{level:D2}";
		}

		public static string GetMyRoomSkinAssetBundleName(string assetBundleName)
		{
			return "mysekai/site/field/my_room_asset/skin/" + assetBundleName;
		}

		public static string GetMyRoomSurfaceAppearanceAssetBundleName(string basePath, string assetBundleName, int colorId)
		{
			return string.Format(basePath, assetBundleName, colorId);
		}

		public static string GetSiteMoveEffectAssetName(string assetName)
		{
			return global::Cysharp.Text.ZString.Format("mysekai/effect/site/harvest/action/{0}", assetName);
		}

		public static string GetMysekaiSEAssetBundleName(string acbFileName)
		{
			return global::Cysharp.Text.ZString.Format("mysekai/sound/se/{0}", acbFileName);
		}

		public static string GetCutSceneAssetName(string assetName)
		{
			return $"mysekai/cut_scene/{assetName}";
		}

		public static string GetMysekaiHouseFloorAssetName()
		{
			return "mdl_static_floor.prefab";
		}

		public static string GetMysekaiHouseWallAssetName()
		{
			return "mdl_static_wall.prefab";
		}

		public static string GetMysekaiHouseDoorAssetName(string assetBundleName)
		{
			return "mdl_" + assetBundleName + "_door_door1.prefab";
		}

		public static string GetMysekaiHouseNavigationMeshName(int level)
		{
			return $"lv_{level:D2}";
		}

		public static string GetBgmName(string assetbundleName)
		{
			return $"mysekai/sound/bgm/{assetbundleName}";
		}

		public static string GetSiteEnvironmentCommonName(string assetbundleName)
		{
			return $"mysekai/effect/site/environment/{assetbundleName}/common";
		}

		public static string GetSiteEnvironmentGlobalName(string assetbundleName)
		{
			return $"mysekai/effect/site/environment/{assetbundleName}/global";
		}

		public static string GetSiteEnvironmentUniqueName(string phenomenaAssetbundleName, string uniqueAssetBundleName)
		{
			return $"mysekai/effect/site/environment/{phenomenaAssetbundleName}/unique/{uniqueAssetBundleName}";
		}

		public static string GetMysekaiCharacterAssetbundleName(string name)
		{
			return "mysekai/character/" + name;
		}

		public static string GetMysekaiPartVoiceBundleName(string bundleName)
		{
			return $"mysekai/talk/part_voice/{bundleName}";
		}

		public static string GetMysekaiPartVoiceAssetName(string assetName, string unit)
		{
			return $"mysekai_part_voice_{assetName}_{unit}";
		}

		public static string GetMysekaiSubCharacterPartVoiceAssetName(string assetName)
		{
			return $"mysekai_part_voice_{assetName}";
		}

		public static string GetMysekaiTutorialVoiceBundleName(string bundleName)
		{
			return $"mysekai/talk/tutorial/voice/{bundleName}";
		}

		public static string GetMysekaiBirthdayTalkVoiceBundleName(string bundleName)
		{
			return $"mysekai/talk/birthday/voice/{bundleName}";
		}

		public static string GetMysekaiTalkVoiceAssetBundleName(string assetName)
		{
			return $"mysekai/talk/voice/{assetName}";
		}

		public static string GetMysekaiSiteMoveObjectAssetBundleName(string assetName)
		{
			return "mysekai/site/move/" + assetName;
		}

		public static string GetHatrvestObjectBundleName(string assetName)
		{
			return "mysekai/site/field/object/" + assetName;
		}

		public static string GetNPCAvatarAssetBandleName(int characterUnitId, int categoryId)
		{
			return $"mdl_sd_1{characterUnitId:D2}_{categoryId:D3}";
		}

		

		public static string GetFixtureTimelineAssetBundleName(string name)
		{
			return "mysekai/fixture_timeline/" + name;
		}

		public static string GetFixtureIdleTimelineAssetBundleName(string fixtureName, string name)
		{
			return "mysekai/fixture_timeline/" + fixtureName + "/" + name;
		}

		public static string GetBirthdayEndCharacterMotionAssetBundleName()
		{
			return "mysekai/birthday/birthday_end_character_motion_data_list";
		}

		public static string GetMysekaiBirthdayPartyAssetBundleName(string name)
		{
			return "mysekai/birthday/" + name;
		}
	}
}
