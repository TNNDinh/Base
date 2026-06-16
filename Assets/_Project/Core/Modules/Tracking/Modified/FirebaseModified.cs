using System.Collections.Generic;
using Assets.Scripts._4.CORE.Frameworks;

public enum FirebaseEvent
{
    tutorial_start,
    tutorial_end,
    button_click,
    purchase_click,
    buy_resource,
    earn_resource,
    spend_resource,
    ads_reward,
    order_complete,
    order_mania_complete,
    remove_item,
    undo_item,
    
    ad_impression,
    
    merge_item,
    generator_tap,
    task_complete,
    energy_depleted,
    inventory_open,
    quit_game,
    use_booster,
    
    ad_loaded,
    ad_reward,
    ad_click
}

public class FirebaseEventConfig : SingletonNormal<FirebaseEventConfig>
{
    //=========Game custom=========
    public int source_item_id = GameConstant.NULL_NUMBER;
    public string source_item_type;
    public int result_item_id = GameConstant.NULL_NUMBER;
    public string result_item_type;

    public int generator_id = GameConstant.NULL_NUMBER;
    public string generator_type;
    public string generator_level;
    public int energy_cost = GameConstant.NULL_NUMBER;
    public int number_tap = GameConstant.NULL_NUMBER;

    public string item_type;

    public int booster_id = GameConstant.NULL_NUMBER;
    public int destination_item_id = GameConstant.NULL_NUMBER;
    public string destination_item_type;

    public int task_id = GameConstant.NULL_NUMBER;
    public int scene_id = GameConstant.NULL_NUMBER;

    public string last_action;

    public string target_type;

    public int inventory_size = GameConstant.NULL_NUMBER;
    public int used_slots = GameConstant.NULL_NUMBER;

    public long energy_current = GameConstant.NULL_NUMBER;
    public int type_generator_cooldown = GameConstant.NULL_NUMBER;
    public int[] id_order_remain;
    public int type_tool_cooldown = GameConstant.NULL_NUMBER;

    public int order_id = GameConstant.NULL_NUMBER;
    public int order_mania_id = GameConstant.NULL_NUMBER;
    public int order_mania_type = GameConstant.NULL_NUMBER;
    //==============================


    // Resource
    public string item_category;

    public string item_name;
    public int item_id = GameConstant.NULL_NUMBER;
    public string source;
    public string event_id;
    public string sourceId;
    public double value = GameConstant.NULL_NUMBER;
    public double remain_value = GameConstant.NULL_NUMBER;
    public double total_spent_value = GameConstant.NULL_NUMBER;
    public double total_earn_value = GameConstant.NULL_NUMBER;
    public double total_bought_value = GameConstant.NULL_NUMBER;
    public string item_spend;
    public long remaining_value = GameConstant.NULL_NUMBER;
    public int level = GameConstant.NULL_NUMBER;
    public string item_buy;
    public string item_earn;

    // Button Click
    public string category;

    public string name;
    public string id;

    // IAP
    public string product_id;
    public string source_detail;
    public string placement;
    public string item_archieve;

    // Tutorial
    public int step_id = GameConstant.NULL_NUMBER;
    public int tut_id = GameConstant.NULL_NUMBER;

    public string step_name;

    // Quest
    public string quest_id;

    // MaxAdsvertising
    public string ad_platform;

    public string ad_source;
    public string ad_unit_name;
    public string ad_format;
    public string currency;
}